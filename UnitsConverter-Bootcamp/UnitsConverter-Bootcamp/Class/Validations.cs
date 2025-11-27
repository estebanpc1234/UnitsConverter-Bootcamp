using System;
using System.Text.RegularExpressions;


namespace UnitsConverter_Bootcamp.Class
{
    static public class Validations
    {
        public static float ConvertStringToFloat(string input)
        {
            if (!float.TryParse(input, out float result))
            {
                throw new FormatException("The input can only have numbers");
            }
            return result;
        }

    }
}
