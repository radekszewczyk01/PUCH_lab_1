using System;

namespace ProjektDotNetApi.Models
{
    public class SalesRecord
    {
        public DateTime Date { get; set; }
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Total => Quantity * Price;
    }
}
