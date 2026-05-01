using System;
using System.Collections.Generic;
using System.Text;

namespace Final_PlantIdApp.Classes.Id
{
    // In cases where only the base info is requested, use this class
    // Abstraction here as well!
    abstract public class BaseIdentification
    {
        public string CommonName { get; set; } = string.Empty;
        public string ScientificName { get; set; } = string.Empty;
    }
}
