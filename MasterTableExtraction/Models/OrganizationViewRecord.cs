using System;
using System.Collections.Generic;
using System.Text;

namespace Master_Table_Extraction.Models
{
    public class OrganisationViewRecord
    {
        public int? NodeId { get; set; }

        public string Level_1 { get; set; } = string.Empty;

        public string Level_2 { get; set; } = string.Empty;

        public string Level_3 { get; set; } = string.Empty;

        public string Level_4 { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Reference { get; set; } = string.Empty;

        public string Node_End_Date { get; set; } = string.Empty;

        public decimal? Apportionment_Factor { get; set; }

        public string Apportionment_Start { get; set; } = string.Empty;

        public string Apportionment_End { get; set; } = string.Empty;

        public string Parent { get; set; } = string.Empty;
    }
}
