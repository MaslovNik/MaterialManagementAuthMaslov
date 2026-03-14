using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MaterialManagementAuth.Models;
using MaterialManagementAuth.DAO;

namespace MaterialManagementAuth.Controllers
{
    [Authorize(Roles = "admin")]
    public class CategoriesController : Controller
    {
        CategoriesDAO categoriesDAO = new CategoriesDAO();

        // GET: /Categories/
        public ActionResult Index()
        {
            return View(categoriesDAO.GetAllCategories());
        }

        // GET: /Categories/Details/5
        public ActionResult Details(int id)
        {
            var category = categoriesDAO.GetCategory(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // GET: /Categories/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: /Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(tb_Categories category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (categoriesDAO.AddCategory(category))
                        return RedirectToAction("Index");
                }
                return View(category);
            }
            catch
            {
                return View(category);
            }
        }

        // GET: /Categories/Edit/5
        public ActionResult Edit(int id)
        {
            var category = categoriesDAO.GetCategory(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: /Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, tb_Categories category)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (categoriesDAO.UpdateCategory(category))
                        return RedirectToAction("Index");
                }
                return View(category);
            }
            catch
            {
                return View(category);
            }
        }

        // GET: /Categories/Delete/5
        public ActionResult Delete(int id)
        {
            var category = categoriesDAO.GetCategory(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        // POST: /Categories/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, tb_Categories category)
        {
            try
            {
                if (categoriesDAO.DeleteCategory(id))
                    return RedirectToAction("Index");
                return View(category);
            }
            catch
            {
                return View(category);
            }
        }
    }
}