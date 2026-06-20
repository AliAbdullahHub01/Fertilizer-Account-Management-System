using System;

namespace FAMS.Models
{
    public class RawMaterial
    {
        public int MaterialId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Category { get; set; }
        public decimal CurrentQty { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal ReorderLevel { get; set; }

        public decimal AverageCost
        {
            get { return CurrentQty > 0 ? CurrentValue / CurrentQty : 0; }
        }

        public RawMaterial() { }
        public RawMaterial(string name, string unit, string category, decimal reorderLevel)
        {
            Name = name; Unit = unit; Category = category; ReorderLevel = reorderLevel;
        }
    }
}
