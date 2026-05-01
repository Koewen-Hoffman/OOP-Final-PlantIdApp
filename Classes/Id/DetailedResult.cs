using System;
using System.Collections.Generic;
using System.Text;

namespace Final_PlantIdApp.Classes.Id
{
    // Inheritance : BaseIdentification -> BaseResult -> DetailedREsult
    public class DetailedResult : BaseResult
    {
        public bool HouseholdSafe { get; set; } = false;
        public bool Poisonous { get; set; } = false;
        public bool IsAWeed { get; set; } = false;
        public bool IsInvasive { get; set; } = false;
    }
}
