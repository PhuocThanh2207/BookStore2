using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Application.Abstractions.Services;
using BookStore.Application.Common;
using BookStore.Application.Features.Catalog;

namespace BookStore.Application.Features.Wishlist
{
    /// <summary>Danh sach sach yeu thich cua khach hang da dang nhap (bang Wishlists).</summary>
    public class WishlistUseCases : UseCaseBase
    {
        private readonly ICurrentUser _user;
        private readonly IClock _clock;

        public WishlistUseCases(IUnitOfWorkFactory uowFactory, ICurrentUser user, IClock clock) : base(uowFactory)
        {
            _user = user;
            _clock = clock;
        }

        public bool IsSaved(long bookId)
        {
            if (!_user.IsAuthenticated || _user.IsAdmin) return false;
            return Query(uow => uow.Wishlists.Contains(_user.Username, bookId));
        }

        public int Count()
        {
            if (!_user.IsAuthenticated || _user.IsAdmin) return 0;
            return Query(uow => uow.Wishlists.Count(_user.Username));
        }

        public List<BookCardDto> List()
        {
            if (!_user.IsAuthenticated || _user.IsAdmin) return new List<BookCardDto>();
            return Query(uow =>
            {
                var ids = uow.Wishlists.GetBookIds(_user.Username);
                if (ids.Count == 0) return new List<BookCardDto>();
                var cats = uow.Categories.GetAll().ToDictionary(c => c.Id);
                var list = new List<BookCardDto>();
                foreach (var id in ids)
                {
                    var b = uow.Books.Get(id);
                    if (b == null || b.IsHidden) continue;
                    if (!cats.TryGetValue(b.CategoryId, out var gr) || gr.IsHidden) continue;
                    if (gr.ParentId != 0 && (!cats.TryGetValue(gr.ParentId, out var lv) || lv.IsHidden)) continue;
                    list.Add(CatalogUseCases.ToCard(b, cats));
                }
                return list;
            });
        }

        public Result<bool> Toggle(long bookId)
        {
            if (!_user.IsAuthenticated) return Result.Fail<bool>("Bạn cần đăng nhập để lưu sách yêu thích.");
            if (_user.IsAdmin) return Result.Fail<bool>("Tài khoản quản trị không dùng danh sách yêu thích.");
            return Run(uow =>
            {
                var book = uow.Books.Get(bookId);
                if (book == null) return Result.NotFound<bool>("Không tìm thấy sách.");
                bool exists = uow.Wishlists.Contains(_user.Username, bookId);
                if (exists) uow.Wishlists.Remove(_user.Username, bookId);
                else uow.Wishlists.Add(_user.Username, bookId, _clock.Now);
                return Result.Ok(!exists);
            });
        }

        public Result Remove(long bookId)
        {
            if (!_user.IsAuthenticated || _user.IsAdmin) return Result.Fail("Không hợp lệ.");
            return Run(uow =>
            {
                uow.Wishlists.Remove(_user.Username, bookId);
                return Result.Ok();
            });
        }
    }
}
