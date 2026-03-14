using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Ajax;
using MaterialManagementAuth.Models;
using MaterialManagementAuth.DAO;
using MyComfort.Validation;

namespace MaterialManagementAuth.Controllers
{
    [Authorize]
    public class MaterialController : Controller
    {
        MaterialDAO materialDAO = new MaterialDAO();
        CategoriesDAO categoriesDAO = new CategoriesDAO();

        // GET: /Material/
        public ActionResult Index(int? categoryId)
        {
            ViewData["categories"] = categoriesDAO.GetAllCategories();

            if (categoryId != null && categoryId > 0)
            {
                return View(materialDAO.GetMaterialsByCategory(categoryId.Value));
            }

            return View(materialDAO.GetAllMaterials());
        }

        // GET: /Material/Details/5
        public ActionResult Details(int id)
        {
            return View(materialDAO.GetMaterial(id));
        }

        protected bool ViewDataSelectList(int categoryId)
        {
            var categories = categoriesDAO.GetAllCategories();
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name", categoryId);
            return categories.Count() > 0;
        }

        // GET: /Material/Create
        [Authorize(Roles = "admin, wholesaler")]
        public ActionResult Create()
        {
            if (!ViewDataSelectList(-1))
                return RedirectToAction("Index");
            return View("Create");
        }

        // POST: /Material/Create
        [HttpPost]
        [Authorize(Roles = "admin, wholesaler")]
        public ActionResult Create(int CategoryId, [Bind(Exclude = "Id")] tb_Materials material)
        {
            if (MaterialValidator.IsValidName(material.Name) &&
                MaterialValidator.IsValidQuantity(material.Quantity) &&
                MaterialValidator.IsValidPrice(material.Price) &&
                MaterialValidator.IsValidUnit(material.Unit) &&
                MaterialValidator.IsValidDescription(material.Description))
            {
                if (materialDAO.AddMaterial(CategoryId, material))
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Ошибка при сохранении в БД");
                }
            }
            else
            {
                if (!MaterialValidator.IsValidName(material.Name))
                    ModelState.AddModelError("Name", "Название должно содержать минимум 2 символа");

                if (!MaterialValidator.IsValidQuantity(material.Quantity))
                    ModelState.AddModelError("Quantity", "Количество не может быть отрицательным");

                if (!MaterialValidator.IsValidPrice(material.Price))
                    ModelState.AddModelError("Price", "Цена должна быть положительным числом");

                if (!MaterialValidator.IsValidUnit(material.Unit))
                    ModelState.AddModelError("Unit", "Единица измерения не может быть пустой");

                if (!MaterialValidator.IsValidDescription(material.Description))
                    ModelState.AddModelError("Description", "Описание слишком длинное (макс. 500 символов)");
            }

            ViewDataSelectList(CategoryId);
            return View("Create");
        }

        // GET: /Material/Edit/5
        [Authorize(Roles = "admin, wholesaler")]
        public ActionResult Edit(int id)
        {
            tb_Materials material = materialDAO.GetMaterial(id);
            if (!ViewDataSelectList(material.CategoryId))
                return RedirectToAction("Index");
            return View(materialDAO.GetMaterial(id));
        }

        // POST: /Material/Edit/5
        [HttpPost]
        [Authorize(Roles = "admin, wholesaler")]
        public ActionResult Edit(int CategoryId, int id, tb_Materials material)
        {
            material.Id = id;

            if (MaterialValidator.IsValidName(material.Name) &&
                MaterialValidator.IsValidQuantity(material.Quantity) &&
                MaterialValidator.IsValidPrice(material.Price) &&
                MaterialValidator.IsValidUnit(material.Unit) &&
                MaterialValidator.IsValidDescription(material.Description))
            {
                if (materialDAO.UpdateMaterial(CategoryId, material))
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Ошибка при обновлении");
                }
            }
            else
            {
                if (!MaterialValidator.IsValidName(material.Name))
                    ModelState.AddModelError("Name", "Название должно содержать минимум 2 символа");

                if (!MaterialValidator.IsValidQuantity(material.Quantity))
                    ModelState.AddModelError("Quantity", "Количество не может быть отрицательным");

                if (!MaterialValidator.IsValidPrice(material.Price))
                    ModelState.AddModelError("Price", "Цена должна быть положительным числом");

                if (!MaterialValidator.IsValidUnit(material.Unit))
                    ModelState.AddModelError("Unit", "Единица измерения не может быть пустой");

                if (!MaterialValidator.IsValidDescription(material.Description))
                    ModelState.AddModelError("Description", "Описание слишком длинное (макс. 500 символов)");
            }

            ViewDataSelectList(CategoryId);
            return View("Edit", materialDAO.GetMaterial(id));
        }

        // GET: /Material/Delete/5
        [Authorize(Roles = "admin")]
        public ActionResult Delete(int id)
        {
            return View("Delete", materialDAO.GetMaterial(id));
        }

        // POST: /Material/Delete/5
        [HttpPost]
        [Authorize(Roles = "admin")]
        public ActionResult Delete(int id, tb_Materials material)
        {
            if (materialDAO.DeleteMaterial(id))
                return RedirectToAction("Index");
            else
                return View("Delete", materialDAO.GetMaterial(id));
        }
    }
}