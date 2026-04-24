using System;
using System.Collections.Generic;
using System.Text;

namespace Final_PlantIdApp.Classes
{
    internal class PlantResult
    {
        // These need to be properies for proper JSON population from Gemini
        public String CommonName { get; set; } = string.Empty;
        public String ScientificName { get; set; } = string.Empty;
        public int ConfidencePercent { get; set; } = 0;
        public string ShortDescription { get; set; } = string.Empty;
        public bool HouseholdSafe { get; set; } = false;
    }
}
