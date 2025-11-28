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
        public static int ConvertStringToInt(string input)
        {
            if (!int.TryParse(input, out int result))
            {
                throw new FormatException("The input can only have numbers");
            }
            return result;
        }

        public static void CheckNumberRange(int min, int max, int input)
        {
            if(input < min ||  input > max)
            {
                throw new ArgumentOutOfRangeException($"The number exceeds the allowed range. Min: {min}, Max: {max} ", innerException: null);
            }
        }

        /// <summary>
        /// Check that the input string is a number; if it is not, throw a format exception.
        /// </summary>
        /// <param name="input">String to check if is a number</param>
        /// <param name="checkIsNumberFloat">Optional parameter, default null, if true checks if the input string is a float instead of an int</param>
        /// <exception cref="FormatException">It will be launched if the input is not a number</exception>
        public static void CheckStringIsNumber(string input, bool? checkIsNumberFloat = null)
        {
            if(checkIsNumberFloat ?? false)
            {
                if(!float.TryParse(input, out _))
                {
                    throw new FormatException("The input can only be a number: integer, positive, negative, or floating point.");
                }
            }
            else
            {
                if(!int.TryParse(input, out _))
                {
                    throw new FormatException("The input can only be a number integer");
                }
            }
        }
    }
}
