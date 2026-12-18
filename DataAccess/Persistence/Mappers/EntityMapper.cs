using BookStore.Domain.Entities;
using BookStore.Domain.Enums;
using BookStore.Domain.ValueObjects;

namespace DataAccess.Persistence.Mappers
{
    using DomainAccount = BookStore.Domain.Entities.Account;

    /// <summary>
    /// Chuyen doi giua dong LINQ to SQL (PageItem, Menu...) va Entity cua Domain (Book, Category...).
    /// Ten cot giu theo giao trinh (Lable, Sumary, OrderKey) chi xuat hien o day.
    /// </summary>
    internal static class EntityMapper
    {
        // ---------- Account (dong CSDL) <-> DomainAccount (cot Permission, Lock, Fullname, CreaDate) ----------
        public static DomainAccount ToEntity(Account row) =>
            new DomainAccount(row.Username, row.Password, row.Fullname, (Role)row.Permission, row.Email,
                        row.Lock, row.Phone, row.Address, row.CreaDate);

        public static void CopyTo(DomainAccount account, Account row)
        {
            row.Username = account.Username;
            row.Password = account.PasswordHash;
            row.Fullname = account.FullName;
            row.Permission = (byte)account.Role;
            row.Email = account.Email;
            row.Lock = account.IsLocked;
            row.Phone = account.Phone;
            row.Address = account.Address;
            row.CreaDate = account.CreatedAt;
        }

        // ---------- Menu <-> Category ----------
        public static Category ToEntity(Menu row) =>
            new Category(row.ID_MN, row.Parent, row.Pos, row.Lable, row.Hide);

        public static void CopyTo(Category c, Menu row)
        {
            row.ID_MN = c.Id;
            row.Parent = c.ParentId;
            row.Pos = (byte)c.Position;
            row.Lable = c.Name;
            row.Hide = c.IsHidden;
        }

        // ---------- PageItem <-> Book ----------
        public static Book ToEntity(PageItem row) =>
            new Book(row.ID_P, row.ID_MN, row.Title, row.Sumary, row.Contents, row.Image,
                     row.Author, row.Publisher, new Money(row.Price), row.Stock, row.OrderKey,
                     row.CreaDate, row.ModiDate, row.Hide);

        public static void CopyTo(Book book, PageItem row)
        {
            row.ID_P = book.Id;
            row.ID_MN = book.CategoryId;
            row.Title = book.Title;
            row.Sumary = book.Summary;
            row.Contents = book.Content;
            row.Image = book.Image;
            row.Author = book.Author;
            row.Publisher = book.Publisher;
            row.Price = book.Price.Amount;
            row.Stock = book.Stock;
            row.OrderKey = book.Views;
            row.CreaDate = book.CreatedAt;
            row.ModiDate = book.ModifiedAt;
            row.Hide = book.IsHidden;
        }
    }
}
