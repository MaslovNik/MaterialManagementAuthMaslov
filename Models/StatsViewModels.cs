using System.Collections.Generic;

namespace MaterialManagementAuth.Models
{
    public class StatsViewModel
    {
        public int TotalCount { get; set; }
        public decimal TotalSum { get; set; }
        public decimal AveragePrice { get; set; }
        public int MinQuantity { get; set; }
        public int MaxQuantity { get; set; }
        public List<CategoryStat> Categories { get; set; } = new List<CategoryStat>();
    }

    public class CategoryStat
    {
        public int CategoryId { get; set; }
        public int Count { get; set; }
        public decimal TotalSum { get; set; }
    }
}