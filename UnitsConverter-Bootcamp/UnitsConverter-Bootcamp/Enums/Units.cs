using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitsConverter_Bootcamp.Enums
{
    internal static class Units
    {

        public enum Temperature
        {
            Fahrenheit = 1,
            Celsius = 2,
            Kelvin = 3
        }

        public enum Distance
        {
            Meter = 1,
            Kilometer = 2,
            Centimeter = 3
        }

        public enum Potence
        {
            Decimal = 1,
            Binary = 2,
            Octal = 3
        }
    }
}
