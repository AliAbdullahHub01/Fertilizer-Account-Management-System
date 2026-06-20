using System;

namespace FAMS.Models
{
    public class PurchaseRecord
    {
        public int PurchaseId { get; set; }
        public int VendorId { get; set; }
        public int MaterialId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime Date { get; set; }
        public string InvoiceNo { get; set; }
        public string RecordedBy { get; set; }

        public PurchaseRecord() { Date = DateTime.Now; }
    }
}
