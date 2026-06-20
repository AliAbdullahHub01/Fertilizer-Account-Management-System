using System;

namespace FAMS.Models
{
    public class ExpenseRecord
    {
        public static readonly string[] Categories = new[]
        {
            "Utilities", "Rent", "Maintenance", "Transport", "Office",
            "Marketing", "Insurance", "Miscellaneous"
        };

        public int ExpenseId { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string SubCategory { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string PaidBy { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public ExpenseRecord() { Date = DateTime.Now; }
        public ExpenseRecord(DateTime date, string category, string subCat, string desc, decimal amount)
        {
            Date = date; Category = category; SubCategory = subCat;
            Description = desc; Amount = amount;
            Month = date.Month; Year = date.Year;
        }
    }
}
