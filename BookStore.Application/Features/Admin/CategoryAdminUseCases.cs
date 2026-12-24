using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Domain.Entities;

namespace BookStore.Application.Features.Admin
{
    public class CategoryRowDto
    {
        public long Id { get; set; }
        public long ParentId { get; set; }
        public string Name { get; set; }
        public int Position { get; set; }
        public bool IsHidden { get; set; }
        public int BookCount { get; set; }
        public int ChildCount { get; set; }
    }

    public class CategorySaveRequest
    {
        public long Id { get; set; }          // 0 = them moi
        public long ParentId { get; set; }    // 0 = cap hoc
        public string Name { get; set; }
        public int Position { get; set; }
        public bool IsHidden { get; set; }
    }

    /// <summary>Ket qua xoa nhieu dong: bao bao nhieu da xoa, dong nao bi bo qua va vi sao.</summary>
    public class BulkResult
    {
        public int Done { get; set; }
        public List<string> Skipped { get; set; } = new List<string>();
    }

    /// <summary>
    /// Quan tri danh muc (R14, bai mau Chuong 7): loc cap hoc -> cac lop, them / sua / xoa, xoa hang loat.
    /// Khong xoa danh muc con sach hoac con danh muc con. Chi quan tri vien moi goi duoc.
    /// </summary>
    public class CategoryAdminUseCases : UseCaseBase
    {
        private const string NotAdmin = "Chỉ quản trị viên mới được làm việc này.";
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public CategoryAdminUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock = null) : base(uowFactory)
        {
            _user = user;
            _clock = clock;
        }

        /// <summary>Cac danh muc con cua parentId (0 = cac cap hoc), kem so sach / so lop.</summary>
        public List<CategoryRowDto> List(long parentId)
        {
            if (!_user.HasMenu(AdminMenuCodes.Categories)) return new List<CategoryRowDto>();
            return Query(uow =>
            {
                var all = uow.Categories.GetAll();
                var counts = uow.Books.CountByCategory();
                return all.Where(c => c.ParentId == parentId).OrderBy(c => c.Position).ThenBy(c => c.Id)
                          .Select(c => ToRow(c, all, counts)).ToList();
            });
        }

        public CategoryRowDto Get(long id)
        {
            if (!_user.HasMenu(AdminMenuCodes.Categories)) return null;
            return Query(uow =>
            {
                var c = uow.Categories.Get(id);
                return c == null ? null : ToRow(c, uow.Categories.GetAll(), uow.Books.CountByCategory());
            });
        }

        /// <summary>Thu tu de xuat cho danh muc moi (cuoi danh sach).</summary>
        public int NextPosition(long parentId)
        {
            return Query(uow =>
            {
                var siblings = uow.Categories.GetAll().Where(c => c.ParentId == parentId).ToList();
                return siblings.Count == 0 ? 1 : System.Math.Min(255, siblings.Max(c => c.Position) + 1);
            });
        }

        public Result<long> Save(CategorySaveRequest r)
        {
            if (!_user.HasMenu(AdminMenuCodes.Categories)) return Result.Fail<long>(NotAdmin);
            return RunWithRetry(uow =>
            {
                if (r.ParentId != 0)
                {
                    var parent = uow.Categories.Get(r.ParentId);
                    if (parent == null || !parent.IsLevel)
                        return Result.Fail<long>("Danh mục cha phải là một cấp học (chỉ có 2 cấp: cấp học → lớp).");
                }

                Category c;
                var now = _clock != null ? _clock.Now : System.DateTime.Now;
                if (r.Id == 0)
                {
                    c = new Category(uow.Categories.NextId(), r.ParentId, r.Position, r.Name, r.IsHidden);
                    uow.Categories.Add(c);
                    AuditLogUseCases.Record(uow, _user.Username, "Thêm danh mục", "Danh mục #" + c.Id, c.Name, now);
                }
                else
                {
                    c = uow.Categories.Get(r.Id);
                    if (c == null) return Result.Fail<long>("Không tìm thấy danh mục.");
                    if (c.ParentId != r.ParentId)
                        return Result.Fail<long>("Không đổi được danh mục cha; hãy tạo danh mục mới rồi chuyển sách sang.");
                    c.Rename(r.Name);
                    c.MoveTo(r.Position);
                    if (r.IsHidden) c.Hide(); else c.Show();
                    uow.Categories.Update(c);
                    AuditLogUseCases.Record(uow, _user.Username, "Cập nhật danh mục", "Danh mục #" + c.Id, c.Name + (c.IsHidden ? " (Ẩn)" : " (Hiện)"), now);
                }
                return Result.Ok(c.Id);
            });
        }

        /// <summary>Xoa 1 hoac nhieu danh muc; danh muc con sach / con lop thi bo qua kem ly do.</summary>
        public Result<BulkResult> Delete(IEnumerable<long> ids)
        {
            if (!_user.HasMenu(AdminMenuCodes.Categories)) return Result.Fail<BulkResult>(NotAdmin);
            return Run(uow =>
            {
                var all = uow.Categories.GetAll().ToList();
                var counts = uow.Books.CountByCategory();
                var report = new BulkResult();
                var deleted = new HashSet<long>();
                // Xoa lop con truoc, cap hoc cha sau de cho phep xoa dong thoi ca cap lan cac lop rong ben trong
                var orderedIds = ids.Distinct()
                    .Select(id => all.FirstOrDefault(x => x.Id == id))
                    .Where(c => c != null)
                    .OrderBy(c => c.IsLevel ? 1 : 0)
                    .ToList();
                foreach (var c in orderedIds)
                {
                    int books = counts.TryGetValue(c.Id, out var n) ? n : 0;
                    int children = all.Count(x => x.ParentId == c.Id && !deleted.Contains(x.Id));
                    if (books > 0) { report.Skipped.Add("“" + c.Name + "” còn " + books + " cuốn sách"); continue; }
                    if (children > 0) { report.Skipped.Add("“" + c.Name + "” còn " + children + " lớp bên trong"); continue; }
                    uow.Categories.Delete(c.Id);
                    deleted.Add(c.Id);
                    report.Done++;
                    AuditLogUseCases.Record(uow, _user.Username, "Xóa danh mục", "Danh mục #" + c.Id, c.Name, _clock != null ? _clock.Now : System.DateTime.Now);
                }
                return Result.Ok(report);
            });
        }

        private static CategoryRowDto ToRow(Category c, IReadOnlyList<Category> all, IDictionary<long, int> counts)
        {
            var childIds = all.Where(x => x.ParentId == c.Id).Select(x => x.Id).ToList();
            int own = counts.TryGetValue(c.Id, out var n) ? n : 0;
            return new CategoryRowDto
            {
                Id = c.Id, ParentId = c.ParentId, Name = c.Name, Position = c.Position, IsHidden = c.IsHidden,
                ChildCount = childIds.Count,
                BookCount = own + childIds.Sum(id => counts.TryGetValue(id, out var m) ? m : 0)
            };
        }
    }
}
