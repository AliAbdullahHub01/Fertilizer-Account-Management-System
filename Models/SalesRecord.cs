using System;

namespace FAMS.Models
{
    public class SalesRecord
    {
        public int SaleId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime Date { get; set; }
        public string InvoiceNo { get; set; }
        public string RecordedBy { get; set; }

        public SalesRecord() { Date = DateTime.Now; }
    }
}
