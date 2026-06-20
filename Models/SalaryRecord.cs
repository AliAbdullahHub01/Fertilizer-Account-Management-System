using System;

namespace FAMS.Models
{
    public class SalaryRecord
    {
        public int SalaryId { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public decimal MonthlySalary { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public SalaryRecord() { PaymentDate = DateTime.Now; }
    }
}
