using System;
using System.Collections.Generic;

namespace FAMS.Models
{
    public class BatchMaterialLine
    {
        public int MaterialId { get; set; }
        public decimal QuantityUsed { get; set; }
        public decimal MaterialCost { get; set; }
    }

    public class ProductionBatch
    {
        public int BatchId { get; set; }
        public int ProductId { get; set; }
        public decimal LaborCost { get; set; }
        public decimal OverheadCost { get; set; }
        public decimal FinishedQty { get; set; }
        public decimal TotalCogm { get; set; }
        public DateTime Date { get; set; }
        public string RecordedBy { get; set; }
        public List<BatchMaterialLine> Materials { get; set; }

        public ProductionBatch() { Date = DateTime.Now; Materials = new List<BatchMaterialLine>(); }
    }
}
