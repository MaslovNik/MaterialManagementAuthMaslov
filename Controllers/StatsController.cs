using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.Mvc;
using MaterialManagementAuth.DAO;
using MaterialManagementAuth.Models; 

namespace MaterialManagementAuth.Controllers
{
    public class StatsController : Controller
    {
        private MaterialDAO materialDAO = new MaterialDAO();

        // GET: Stats
        public ActionResult Index()
        {
            return View();
        }

        // Последовательная версия
        public ActionResult Sequential()
        {
            var materials = materialDAO.GetAllMaterials().ToList();
            Stopwatch sw = Stopwatch.StartNew();

            // Сбор статистики последовательно
            var stats = CalculateStatsSequential(materials);

            sw.Stop();
            ViewBag.Time = sw.ElapsedMilliseconds;
            ViewBag.Type = "Последовательно";
            ViewBag.Stats = stats;

            return View("Result");
        }

        // Параллельная версия
        public ActionResult Parallel()
        {
            var materials = materialDAO.GetAllMaterials().ToList();
            Stopwatch sw = Stopwatch.StartNew();

            // Сбор статистики параллельно
            var stats = CalculateStatsParallel(materials);

            sw.Stop();
            ViewBag.Time = sw.ElapsedMilliseconds;
            ViewBag.Type = "Параллельно";
            ViewBag.Stats = stats;

            return View("Result");
        }

        // Последовательные вычисления
        private StatsViewModel CalculateStatsSequential(List<tb_Materials> materials)
        {
            var stats = new StatsViewModel();

            stats.TotalCount = materials.Count;

            // Общая стоимость
            foreach (var m in materials)
                stats.TotalSum += m.Price * m.Quantity;

            // Средняя цена
            if (materials.Count > 0)
                stats.AveragePrice = materials.Average(m => m.Price);

            // Мин/макс количество
            stats.MinQuantity = materials.Min(m => m.Quantity);
            stats.MaxQuantity = materials.Max(m => m.Quantity);

            // Группировка по категориям
            stats.Categories = materials
                .GroupBy(m => m.CategoryId)
                .Select(g => new CategoryStat
                {
                    CategoryId = g.Key,
                    Count = g.Count(),
                    TotalSum = g.Sum(m => m.Price * m.Quantity)
                })
                .ToList();

            return stats;
        }

        // Параллельные вычисления
        private StatsViewModel CalculateStatsParallel(List<tb_Materials> materials)
        {
            var stats = new StatsViewModel();
            stats.TotalCount = materials.Count;

            // Общая стоимость (параллельно)
            object lockObj = new object();
            System.Threading.Tasks.Parallel.ForEach(materials, m =>
            {
                lock (lockObj)
                {
                    stats.TotalSum += m.Price * m.Quantity;
                }
            });

            // Средняя цена (можно оставить LINQ, он внутри не параллельный)
            if (materials.Count > 0)
                stats.AveragePrice = materials.Average(m => m.Price);

            // Мин/макс количество (параллельно)
            stats.MinQuantity = int.MaxValue;
            stats.MaxQuantity = int.MinValue;

            System.Threading.Tasks.Parallel.ForEach(materials, m =>
            {
                lock (lockObj)
                {
                    if (m.Quantity < stats.MinQuantity) stats.MinQuantity = m.Quantity;
                    if (m.Quantity > stats.MaxQuantity) stats.MaxQuantity = m.Quantity;
                }
            });

            // Группировка по категориям (параллельно)
            var categoryStats = new Dictionary<int, CategoryStat>();
            System.Threading.Tasks.Parallel.ForEach(materials, m =>
            {
                lock (lockObj)
                {
                    if (!categoryStats.ContainsKey(m.CategoryId))
                    {
                        categoryStats[m.CategoryId] = new CategoryStat
                        {
                            CategoryId = m.CategoryId,
                            Count = 0,
                            TotalSum = 0
                        };
                    }
                    categoryStats[m.CategoryId].Count++;
                    categoryStats[m.CategoryId].TotalSum += m.Price * m.Quantity;
                }
            });

            stats.Categories = categoryStats.Values.ToList();

            return stats;
        }
    }
}