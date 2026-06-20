using System;

namespace FAMS.Models
{
    public class Customer
    {
        public const int MAX_CUSTOMERS = 200;
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal OutstandingReceivable { get; set; }

        public Customer() { }
        public Customer(string name, string contact, string address, decimal creditLimit)
        {
            Name = name; ContactNumber = contact; Address = address; CreditLimit = creditLimit;
        }
    }
}
