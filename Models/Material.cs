using System;
using System.Collections.Generic;

namespace MaterialManagementAuth.Models
{
    public class Material
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public List<Material> MaterialList { get; set; }
    }
}