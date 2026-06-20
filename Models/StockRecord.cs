using System;

namespace FAMS.Models
{
    public class StockRecord
    {
        public decimal StoreValue { get; set; }
        public decimal ProcessValue { get; set; }
        public decimal SoldValue { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
