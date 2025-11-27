using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.Reflection;
using UnitsConverter_Bootcamp.Enums;
using UnitsConverter_Bootcamp.Class;

namespace UnitsConverter_Bootcamp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MainMenu();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();

                Type unitsType = typeof(Units);
                Type[] unitsTypeArray = unitsType.GetNestedTypes();
                int i = 1;

                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine("        Welcome To The Conversion System");
                Console.WriteLine("-----------------------------------------------");
                Console.WriteLine("Options:\n");

                foreach (var unitType in unitsTypeArray)
                {
                    Console.WriteLine($"{i++}. " + unitType.Name);
                }
                Console.WriteLine("0. Exit\n");

                int opc = int.Parse(Console.ReadLine());
                var unitsSelectedArray = Enum.GetNames(unitsTypeArray[opc-1]);
 
                if (opc != 0) SelectionUnitsMenu(unitsSelectedArray);
                else break;

            }

            Console.Clear();
            Console.WriteLine("Chao!!!!");
        }

        static void SelectionUnitsMenu(string[] units) 
        {
            while(true)
            {
                Console.Clear();

                int i = 1;
                Console.WriteLine("----------------------------");
                Console.WriteLine("   Choose the first unit");
                Console.WriteLine("----------------------------");
                foreach (var unit in units)
                {
                    Console.WriteLine($"{i++}. {unit}");
                }
                Console.WriteLine("0. Back\n");

                int firsUnitTypeNumber = int.Parse(Console.ReadLine());
                if(firsUnitTypeNumber == 0) break;

                firsUnitTypeNumber--;
                var firsUnitType = units[firsUnitTypeNumber];
                var units2 = units.ToList();
                units2.Remove(firsUnitType);

                i = 1;
                Console.WriteLine();
                Console.WriteLine("----------------------------");
                Console.WriteLine("   Choose the second unit");
                Console.WriteLine("----------------------------");
                foreach (var unit in units2)
                {
                    Console.WriteLine($"{i++}. {unit}");
                }
                Console.WriteLine("0. Back\n");

                int secondUnitTypeNumber = int.Parse(Console.ReadLine());
                if (secondUnitTypeNumber == 0) break;

                secondUnitTypeNumber--;
                var secondUnitType = units2[secondUnitTypeNumber];
                Console.WriteLine("-------------------------------------------------------------------");
                Console.WriteLine($"     Write the amount of {firsUnitType} for convert to {secondUnitType}");
                Console.WriteLine("--------------------------------------------------------------------\n");
                Console.Write("Amount:");
                string valueToConvert = Console.ReadLine()!;

                UnitConversionMenu(firsUnitType, secondUnitType, valueToConvert);
            }
           
        }

        static void UnitConversionMenu(string firsUnitType, string SecondUnitType,string valueToConvert)
        {
            string methodName = $"Convert{firsUnitType}To{SecondUnitType}";
            Type conversionType = typeof(Conversions);

            MethodInfo conversionMethod = conversionType.GetMethod(methodName);
            Object result = conversionMethod.Invoke(null, new object[] {valueToConvert});

            Console.Clear();
            Console.WriteLine($"The result of convert {valueToConvert} {firsUnitType} to {SecondUnitType} is {result.ToString()}");
            Console.ReadKey();

        }
    }
}
