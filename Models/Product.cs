using System;

namespace FAMS.Models
{
    public class Product
    {
        public const int MAX_PRODUCTS = 50;
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal TotalCostValue { get; set; }

        public decimal AverageCost
        {
            get { return CurrentStock > 0 ? TotalCostValue / CurrentStock : 0; }
        }

        public Product() { }
        public Product(string name, string unit, decimal sellingPrice)
        {
            Name = name; Unit = unit; SellingPrice = sellingPrice;
        }
    }
}
