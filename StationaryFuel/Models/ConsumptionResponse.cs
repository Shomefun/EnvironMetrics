using System;
using System.Collections.Generic;
using System.Text;

namespace Stationary_Fuel_extraction.Models
{
 

    public class ConsumptionResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = "";

        public FuelConsumptionData Data { get; set; } = new();
    }

    public class FuelConsumptionData
    {
        public List<ConsumptionRecord> ActiveData { get; set; } = new();

        public List<ConsumptionRecord> ModelledData { get; set; } = new();
    }
}
