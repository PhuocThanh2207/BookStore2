using System.Collections.Generic;
using System.Linq;
using BookStore.Application.Abstractions.Persistence;
using BookStore.Domain.Entities;
using DataAccess.Persistence.Mappers;

namespace DataAccess.Persistence.Repositories
{
    /// <summary>Hien thuc ICategoryRepository tren bang Menus.</summary>
    internal class LinqCategoryRepository : ICategoryRepository
    {
        private readonly BookStoreDataContext _db;

        public LinqCategoryRepository(BookStoreDataContext db)
        {
            _db = db;
        }

        public Category Get(long id)
        {
            var row = _db.Menus.SingleOrDefault(m => m.ID_MN == id);
            return row == null ? null : EntityMapper.ToEntity(row);
        }

        public long NextId() => (_db.Menus.Max(m => (long?)m.ID_MN) ?? 0) + 1;

        public void Add(Category category)
        {
            var row = new Menu();
            EntityMapper.CopyTo(category, row);
            _db.Menus.InsertOnSubmit(row);
        }

        public void Update(Category category)
        {
            var row = _db.Menus.Single(m => m.ID_MN == category.Id);
            EntityMapper.CopyTo(category, row);
        }

        public void Delete(long id)
        {
            var row = _db.Menus.SingleOrDefault(m => m.ID_MN == id);
            if (row != null) _db.Menus.DeleteOnSubmit(row);
        }

        public IReadOnlyList<Category> GetAll() =>
            _db.Menus.OrderBy(m => m.Parent).ThenBy(m => m.Pos).ThenBy(m => m.ID_MN)
               .AsEnumerable().Select(EntityMapper.ToEntity).ToList();
    }
}
