using System;
using System.Collections.Generic;
using System.Text;

namespace Final_PlantIdApp.Classes.Id
{
    // Inheritance - For more detailed results
    public class BaseResult : BaseIdentification
    {
        // For ecapsulation, ony real application is see here.
        private int _confidencePercent;

        // These need to be properies for proper JSON population from Gemini
        public int ConfidencePercent
        {
            get => _confidencePercent;
            set
            {
                // Ensure that gemini doesnt give a negative result
                if (value < 0) _confidencePercent = 1;
                else if (value > 100) _confidencePercent = 99;
                else _confidencePercent = value;
            }
        }
        public string ShortDescription { get; set; } = string.Empty;
    }
}
