using BookStore.Domain.Common;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// Danh muc (bang Menus). ParentId = 0: cap hoc (Tieu hoc, THCS, THPT); khac 0: lop.
    /// </summary>
    public class Category
    {
        public long Id { get; private set; }
        public long ParentId { get; private set; }
        public int Position { get; private set; }
        public string Name { get; private set; }
        public bool IsHidden { get; private set; }

        public bool IsLevel => ParentId == 0;

        public Category(long id, long parentId, int position, string name, bool isHidden)
        {
            DomainException.When(id <= 0, "Mã danh mục không hợp lệ.");
            DomainException.When(parentId < 0 || parentId == id, "Danh mục cha không hợp lệ.");
            Id = id;
            ParentId = parentId;
            Rename(name);
            MoveTo(position);
            IsHidden = isHidden;
        }

        public void Rename(string name)
        {
            name = (name ?? "").Trim();
            DomainException.When(name.Length == 0, "Tên danh mục không được trống.");
            DomainException.When(name.Length > 200, "Tên danh mục tối đa 200 ký tự.");
            Name = name;
        }

        public void MoveTo(int position)
        {
            DomainException.When(position < 1 || position > 255, "Thứ tự phải từ 1 đến 255.");
            Position = position;
        }

        public void Hide() => IsHidden = true;
        public void Show() => IsHidden = false;
    }
}
