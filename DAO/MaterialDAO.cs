using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MaterialManagementAuth.Models;
using log4net; 

namespace MaterialManagementAuth.DAO
{
    public class MaterialDAO
    {
        // Создаем экземпляр класса сущностей
        private MaterialManagementEntities _entities = new MaterialManagementEntities();

        // Объявляем логгер
        private static readonly ILog log = LogManager.GetLogger(typeof(MaterialDAO));

        // Получение всех материалов
        public IEnumerable<tb_Materials> GetAllMaterials()
        {
            log.Debug("Запрос всех материалов из БД");
            var result = (from m in _entities.tb_Materials select m).ToList();
            log.Debug($"Получено {result.Count} материалов");
            return result;
        }

        // Получение материалов по категории
        public IEnumerable<tb_Materials> GetMaterialsByCategory(int categoryId)
        {
            log.Debug($"Запрос материалов по категории ID = {categoryId}");
            var result = (from m in _entities.tb_Materials
                          where m.CategoryId == categoryId
                          select m).ToList();
            log.Debug($"Найдено {result.Count} материалов в категории {categoryId}");
            return result;
        }

        // Получение материала по ID
        public tb_Materials GetMaterial(int id)
        {
            log.Debug($"Запрос материала с ID = {id}");
            var material = (from m in _entities.tb_Materials
                            where m.Id == id
                            select m).FirstOrDefault();

            if (material != null)
                log.Debug($"Материал найден: {material.Name}");
            else
                log.Warn($"Материал с ID = {id} не найден");

            return material;
        }

        // Получение категории по ID
        public tb_Categories GetCategory(int? id)
        {
            if (id != null)
            {
                log.Debug($"Запрос категории с ID = {id}");
                return (from c in _entities.tb_Categories
                        where c.Id == id
                        select c).FirstOrDefault();
            }
            else
            {
                log.Debug("Запрос первой категории (ID = null)");
                return (from c in _entities.tb_Categories
                        select c).FirstOrDefault();
            }
        }

        // Получение всех категорий
        public IEnumerable<tb_Categories> GetAllCategories()
        {
            log.Debug("Запрос всех категорий");
            return (from c in _entities.tb_Categories
                    select c).ToList();
        }

        // Добавление материала
        public bool AddMaterial(int categoryId, tb_Materials material)
        {
            try
            {
                log.Info($"Добавление нового материала: {material.Name}, " +
                        $"категория ID = {categoryId}, количество: {material.Quantity}, " +
                        $"цена: {material.Price}, единица: {material.Unit}");

                // Связываем материал с категорией
                material.CategoryId = categoryId;

                // Добавляем запись
                _entities.tb_Materials.Add(material);
                _entities.SaveChanges();

                log.Info($"Материал успешно добавлен с ID = {material.Id}");
                return true;
            }
            catch (Exception ex)
            {
                log.Error($"Ошибка при добавлении материала {material.Name}", ex);
                return false;
            }
        }

        // Обновление материала
        public bool UpdateMaterial(int categoryId, tb_Materials material)
        {
            try
            {
                log.Info($"Обновление материала ID = {material.Id}: {material.Name}");

                var originalMaterial = GetMaterial(material.Id);

                if (originalMaterial != null)
                {
                    // Обновляем свойства
                    originalMaterial.Name = material.Name;
                    originalMaterial.Description = material.Description;
                    originalMaterial.Price = material.Price;
                    originalMaterial.Quantity = material.Quantity;
                    originalMaterial.Unit = material.Unit;
                    originalMaterial.CategoryId = categoryId;

                    _entities.SaveChanges();

                    log.Info($"Материал ID = {material.Id} успешно обновлен");
                    return true;
                }

                log.Warn($"Материал ID = {material.Id} не найден для обновления");
                return false;
            }
            catch (Exception ex)
            {
                log.Error($"Ошибка при обновлении материала ID = {material.Id}", ex);
                return false;
            }
        }

        // Удаление материала
        public bool DeleteMaterial(int id)
        {
            try
            {
                log.Info($"Удаление материала ID = {id}");

                var material = GetMaterial(id);
                if (material != null)
                {
                    _entities.tb_Materials.Remove(material);
                    _entities.SaveChanges();

                    log.Info($"Материал ID = {id} успешно удален");
                    return true;
                }

                log.Warn($"Материал ID = {id} не найден для удаления");
                return false;
            }
            catch (Exception ex)
            {
                log.Error($"Ошибка при удалении материала ID = {id}", ex);
                return false;
            }
        }
    }
}