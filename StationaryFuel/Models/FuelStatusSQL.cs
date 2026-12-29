using System;
using System.Collections.Generic;
using System.Text;

namespace Stationary_Fuel_extraction.Models
{
    public class FuelStatusSQl
    {
        public int FileId { get; set; }

        public int NodeId { get; set; }

        public string Status { get; set; } = "";

        public int RowCount { get; set; }

        public string Error { get; set; } = "";

        public DateTime LastUpdated { get; set; }
    }
}

