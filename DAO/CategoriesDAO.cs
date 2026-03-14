using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MaterialManagementAuth.Models;

namespace MaterialManagementAuth.DAO
{
    public class CategoriesDAO
    {
        private MaterialManagementEntities _entities = new MaterialManagementEntities();

        // Получение всех категорий
        public IEnumerable<tb_Categories> GetAllCategories()
        {
            return (from c in _entities.tb_Categories
                    select c).ToList();
        }

        // Получение категории по ID
        public tb_Categories GetCategory(int id)
        {
            return (from c in _entities.tb_Categories
                    where c.Id == id
                    select c).FirstOrDefault();
        }

        // Добавление категории
        public bool AddCategory(tb_Categories category)
        {
            try
            {
                _entities.tb_Categories.Add(category);
                _entities.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Обновление категории
        public bool UpdateCategory(tb_Categories category)
        {
            try
            {
                var original = GetCategory(category.Id);
                if (original != null)
                {
                    original.Name = category.Name;
                    original.Description = category.Description;
                    _entities.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // Удаление категории
        public bool DeleteCategory(int id)
        {
            try
            {
                var category = GetCategory(id);
                if (category != null)
                {
                    _entities.tb_Categories.Remove(category);
                    _entities.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}