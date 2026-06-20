using System;

namespace FAMS.Models
{
    public class Vendor
    {
        public int VendorId { get; set; }
        private string _name;
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Vendor name cannot be empty.");
                _name = value.Trim();
            }
        }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Ntn { get; set; }
        public decimal OutstandingBalance { get; set; }

        public Vendor() { }
        public Vendor(string name, string contact, string address, string ntn)
        {
            Name = name; ContactNumber = contact; Address = address; Ntn = ntn;
        }
    }
}
