using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOQExporter
{
    /// <summary>
    /// Represents a single item in the Bill of Quantities (BOQ).
    /// </summary>
    public class BOQItem
    {
        public string ItemCode { get; set; }      
        public string Description { get; set; } 
        public double Quantity { get; set; }      
        public string Unit { get; set; }
    }
}
