using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using MaterialManagementAuth.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace MaterialManagementAuth.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Admin/Users
        public ActionResult Users()
        {
            var users = db.Users.ToList();
            var roles = db.Roles.ToDictionary(r => r.Id, r => r.Name);

            ViewBag.Roles = roles;
            return View(users);
        }

        // POST: Admin/ChangeRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeRole(string userId, string newRole)
        {
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            var currentRoles = userManager.GetRoles(userId);

            // Удаляем все текущие роли
            foreach (var role in currentRoles.ToList())
            {
                userManager.RemoveFromRole(userId, role);
            }

            // Добавляем новую роль
            userManager.AddToRole(userId, newRole);

            return RedirectToAction("Users");
        }

        // POST: Admin/DeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteUser(string userId)
        {
            var user = db.Users.Find(userId);
            if (user != null && user.UserName != "admin@comfort.com") // защита от удаления самого себя
            {
                db.Users.Remove(user);
                db.SaveChanges();
            }
            return RedirectToAction("Users");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}