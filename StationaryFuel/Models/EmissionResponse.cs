using System;
using System.Collections.Generic;
using System.Text;

namespace Stationary_Fuel_extraction.Models
{
    public class EmissionResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public EmissionData Data { get; set; }
    }

    public class EmissionData
    {
        public List<EmissionRecord> ActiveData { get; set; }

        public List<EmissionRecord> ModelledData { get; set; }
    }
}
