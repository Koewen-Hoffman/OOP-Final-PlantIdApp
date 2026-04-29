using System;
using System.Collections.Generic;
using System.Text;

namespace Final_PlantIdApp.Classes
{
    public class PlantResult
    {
        // These need to be properies for proper JSON population from Gemini
        public string CommonName { get; set; } = string.Empty;
        public string ScientificName { get; set; } = string.Empty;
        public int ConfidencePercent { get; set; } = 0;
        public string ShortDescription { get; set; } = string.Empty;
        public bool HouseholdSafe { get; set; } = false;
    }
}
