using System;
using System.Windows.Markup;
using UnitsConverter_Bootcamp.Enums;

namespace UnitsConverter_Bootcamp.Class
{
    public static class Conversions
    {
        public static string[] binaryAndOctal = { "000", "001", "010", "011", "100", "101", "110", "111" };

        #region Temperature
        public static string ConvertFahrenheitToCelsius(string farenheit)
        {
            float value = Validations.ConvertStringToFloat(farenheit);
            return ((value - 32) / 1.8f).ToString();
        }
        public static string ConvertCelsiusToFahrenheit(string celsius)
        {
            float value = Validations.ConvertStringToFloat(celsius);
            return ((value * 1.8f) + 32).ToString();
        }
        public static string ConvertKelvinToFahrenheit(string kelvin)
        {
            float value = Validations.ConvertStringToFloat(kelvin);
            return ((value - 273.15f) * 1.8f + 32).ToString();
        }
        public static string ConvertFahrenheitToKelvin(string farenheit)
        {
            float value = Validations.ConvertStringToFloat(farenheit);
            return ((value - 32) * (5f / 9f) + 273.15f).ToString();
        }
        public static string ConvertKelvinToCelsius(string kelvin)
        {
            return ConvertFahrenheitToCelsius(ConvertKelvinToFahrenheit(kelvin));
        }
        public static string ConvertCelsiusToKelvin(string celsius)
        {
            return ConvertFahrenheitToKelvin(ConvertCelsiusToFahrenheit(celsius));
        }

        #endregion Temperature

        #region Distance
        public static string ConvertMeterToCentimeter(string meters)
        {
            return (Validations.ConvertStringToFloat(meters) * 100).ToString();
        }
        public static string ConvertCentimeterToMeter(string centimer)
        {
            return (Validations.ConvertStringToFloat(centimer) / 100).ToString();
        }
        public static string ConvertMeterToKilometer(string meters)
        {
            return (Validations.ConvertStringToFloat(meters) / 1000).ToString();
        }
        public static string ConvertKilometerToMeter(string kilometer)
        {
            return (Validations.ConvertStringToFloat(kilometer) * 1000).ToString();
        }
        public static string ConvertKilometerToCentimeter(string kilometer)
        {
            float value = Validations.ConvertStringToFloat(kilometer);
            return (value * 100000).ToString();
        }
        public static string ConvertCentimeterToKilometer(string kilometer)
        {
            float value = Validations.ConvertStringToFloat(kilometer);
            return (value / 100000).ToString();
        }
        #endregion Distance

        #region Potence

        public static string ConvertBinaryToDecimal(string binary)
        {
            Validations.CheckInputIsBinaryNumber(binary);

            char[] binaryArray = binary.ToCharArray();
            Array.Reverse(binaryArray);

            int @decimal = 0;
            for (int i = 0; i < binaryArray.Length; i++)
            {
                if (binaryArray[i] == '1')
                {
                    @decimal += (int)Math.Pow(2, i);
                }
            }
            return @decimal.ToString();
        }
        public static string ConvertDecimalToBinary(string @decimal)
        {
            int intDecimal = Validations.ConvertStringToInt(@decimal);
            string binary = "";
            while (intDecimal > 0)
            {
                binary = binary + (intDecimal % 2).ToString();
                intDecimal = intDecimal / 2;
            }

            char[] binaryArray = binary.ToCharArray();
            Array.Reverse(binaryArray);

            return new string(binaryArray);
        }
        public static string ConvertOctalToDecimal(string octal)
        {
            Validations.CheckInputIsOctal(octal);

            char[] octalArray = octal.ToCharArray();
            Array.Reverse(octalArray);

            int @decimal = 0;
            for (int i = 0; i < octalArray.Length; i++)
            {
                int digit = octalArray[i] - '0';
                @decimal += digit * (int)Math.Pow(8, i);
            }
            return @decimal.ToString();
        }
        public static string ConvertDecimalToOctal(string @decimal)
        {
            int intDecimal = Validations.ConvertStringToInt(@decimal);
            string octal = "";
            while (intDecimal > 0)
            {
                octal = octal + (intDecimal % 8).ToString();
                intDecimal = intDecimal / 8;
            }

            char[] octalArray = octal.ToCharArray();
            Array.Reverse(octalArray);

            return new string(octalArray);
        }
        public static string ConvertOctalToBinary(string octal)
        {
            Validations.CheckInputIsOctal(@octal);
            var octalArray = octal.ToCharArray();
            string binary = "";

            foreach (char number in octalArray)
            {
                int intNumber = number - '0';
                binary += binaryAndOctal[intNumber];
            }
            return binary;
        }
        public static string ConvertBinaryToOctal(string binary)
        {
            return ConvertDecimalToOctal(ConvertBinaryToDecimal(binary));
        }

        #endregion Potence
    }
}
