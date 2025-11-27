using System;
using UnitsConverter_Bootcamp.Enums;

namespace UnitsConverter_Bootcamp.Class
{
    public static class Conversions
    {

        public static string ConvertFahrenheitToCelsius(string farenheit)
        {
            float value = float.Parse(farenheit);
            return ((value - 32) / 1.8f).ToString();
        }
        public static string ConvertCelsiusToFahrenheit(string celsius)
        {
            float value = float.Parse(celsius);
            return ((value * 1.8f) + 32).ToString();
        }
        public static string ConvertKelvinToFahrenheit(string kelvin)
        {
            float value = float.Parse(kelvin);
            return ((value - 273.15f) * 1.8f + 32).ToString();
        }
        public static string ConvertFahrenheitToKelvin(string farenheit)
        {
            float value = float.Parse(farenheit);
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

    }
}
