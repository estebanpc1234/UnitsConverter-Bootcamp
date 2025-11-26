using System;
using UnitsConverter_Bootcamp.Enums;

namespace UnitsConverter_Bootcamp.Class
{
    internal class Conversions
    {

        string ConvertFarenheitToCelsius(float farenheit)
        {
            return ((farenheit - 32) / 1.8f).ToString();
        }
        string ConvertCelsiusToFarenheit(float celsius)
        {
            return ((celsius * 1.8f) + 32).ToString();
        }
        string ConvertKelvinToFarenheit(float kelvin)
        {
            return ((kelvin - 273.15f) * 1.8f + 32).ToString();
        }
        string ConvertFarenheitToKelvin(float farenheit)
        {
            return ((farenheit - 32) * (5f / 9f) + 273.15f).ToString();
        }

      


    }
}
