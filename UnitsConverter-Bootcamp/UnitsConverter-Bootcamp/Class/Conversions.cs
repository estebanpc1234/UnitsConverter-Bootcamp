using System;
using System.Windows.Markup;
using UnitsConverter_Bootcamp.Enums;

namespace UnitsConverter_Bootcamp.Class
{
    public static class Conversions
    {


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
            return  (Validations.ConvertStringToFloat(meters)* 100).ToString();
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
    }
}
