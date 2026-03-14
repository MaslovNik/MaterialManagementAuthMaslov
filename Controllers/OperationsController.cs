using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MaterialManagementAuth.Models;
using Microsoft.AspNet.Identity;

namespace MaterialManagementAuth.Controllers
{
    [Authorize(Roles = "admin, wholesaler")]
    public class OperationsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Operations
        public ActionResult Index()
        {
            var operations = db.Operations.ToList();

            // Загружаем названия материалов
            var materialIds = operations.Select(o => o.MaterialId).Distinct().ToList();
            var materials = db.Set<tb_Materials>()
                              .Where(m => materialIds.Contains(m.Id))
                              .Select(m => new { m.Id, m.Name })
                              .ToDictionary(m => m.Id, m => m.Name);
            ViewBag.MaterialNames = materials;

            // Загружаем имена пользователей
            var userIds = operations.Select(o => o.UserId).Distinct().ToList();
            var users = db.Users
                          .Where(u => userIds.Contains(u.Id))
                          .Select(u => new { u.Id, u.Email })
                          .ToDictionary(u => u.Id, u => u.Email);
            ViewBag.UserNames = users;

            return View(operations);
        }

        // GET: Operations/Report
        public ActionResult Report(DateTime? startDate, DateTime? endDate)
        {
            var query = db.Operations.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(o => o.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(o => o.Date <= endDate.Value);

            var operations = query.ToList();

            // Загружаем названия материалов
            var materialIds = operations.Select(o => o.MaterialId).Distinct().ToList();
            var materials = db.Set<tb_Materials>()
                              .Where(m => materialIds.Contains(m.Id))
                              .Select(m => new { m.Id, m.Name })
                              .ToDictionary(m => m.Id, m => m.Name);
            ViewBag.MaterialNames = materials;

            // Загружаем имена пользователей
            var userIds = operations.Select(o => o.UserId).Distinct().ToList();
            var users = db.Users
                          .Where(u => userIds.Contains(u.Id))
                          .Select(u => new { u.Id, u.Email })
                          .ToDictionary(u => u.Id, u => u.Email);
            ViewBag.UserNames = users;

            return View(operations);
        }

        // GET: Operations/Create
        public ActionResult Create()
        {
            var materials = db.Set<tb_Materials>()
                              .Select(m => new { m.Id, m.Name })
                              .ToList();
            ViewBag.MaterialId = new SelectList(materials, "Id", "Name");
            return View();
        }

        // POST: Operations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Type,Quantity,MaterialId")] Operation operation)
        {
            if (ModelState.IsValid)
            {
                operation.Date = DateTime.Now;
                operation.UserId = User.Identity.GetUserId();
                db.Operations.Add(operation);
                db.SaveChanges();

                if (operation.Type == "Приход")
                {
                    db.Database.ExecuteSqlCommand(
                        "UPDATE tb_Materials SET Quantity = Quantity + {0} WHERE Id = {1}",
                        operation.Quantity, operation.MaterialId);
                }
                else if (operation.Type == "Отгрузка")
                {
                    db.Database.ExecuteSqlCommand(
                        "UPDATE tb_Materials SET Quantity = Quantity - {0} WHERE Id = {1}",
                        operation.Quantity, operation.MaterialId);
                }

                return RedirectToAction("Index");
            }

            var materials = db.Set<tb_Materials>()
                              .Select(m => new { m.Id, m.Name })
                              .ToList();
            ViewBag.MaterialId = new SelectList(materials, "Id", "Name", operation.MaterialId);
            return View(operation);
        }

        // GET: Operations/ExportToCsv
        public ActionResult ExportToCsv(DateTime? startDate, DateTime? endDate)
        {
            // 1. Загружаем все операции
            var allOperations = db.Operations.ToList();

            // 2. Фильтруем в памяти
            var operations = allOperations;
            if (startDate.HasValue)
                operations = operations.Where(o => o.Date >= startDate.Value).ToList();
            if (endDate.HasValue)
                operations = operations.Where(o => o.Date <= endDate.Value).ToList();

            // 3. Загружаем материалы отдельно
            var materialIds = operations.Select(o => o.MaterialId).Distinct().ToList();
            var materials = db.Set<tb_Materials>()
                              .Where(m => materialIds.Contains(m.Id))
                              .Select(m => new { m.Id, m.Name })
                              .ToDictionary(m => m.Id, m => m.Name);

            // 4. Загружаем пользователей отдельно
            var userIds = operations.Select(o => o.UserId).Distinct().ToList();
            var users = db.Users
                          .Where(u => userIds.Contains(u.Id))
                          .Select(u => new { u.Id, u.Email })
                          .ToDictionary(u => u.Id, u => u.Email);

            // 5. Формируем CSV
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Тип;Материал;Количество;Дата;Пользователь");

            foreach (var item in operations)
            {
                var materialName = materials.ContainsKey(item.MaterialId) ? materials[item.MaterialId] : item.MaterialId.ToString();
                var userName = users.ContainsKey(item.UserId) ? users[item.UserId] : item.UserId.ToString();
                var dateStr = item.Date.ToString("dd.MM.yyyy HH:mm");

                csv.AppendLine($"{item.Type};{materialName};{item.Quantity};{dateStr};{userName}");
            }

            byte[] bytes = System.Text.Encoding.UTF8.GetPreamble()
                              .Concat(System.Text.Encoding.UTF8.GetBytes(csv.ToString()))
                              .ToArray();
            return File(bytes, "text/csv", $"Operations_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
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