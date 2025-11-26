using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.Reflection;
using UnitsConverter_Bootcamp.Enums;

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
                var firsUnitType = units.GetValue(firsUnitTypeNumber);
                var units2 = units.Where(x => x != firsUnitType);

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
                var secondUnitType = units[secondUnitTypeNumber];

                Console.WriteLine($"Write the amount of {firsUnitType} for convert to {secondUnitType}");
                string valueToConvert = Console.ReadLine()!;
            }
           
        }

        static void UnitConversionMenu(string firsUnitType, string SecondUnitType,string valueToConvert)
        {
            Type conversionType = typeof(Conversion);
            MethodInfo conversionMethod = conversionType.GetMethod($"Convert{firsUnitType}To{SecondUnitType}");
            Object result = conversionMethod.Invoke(null, new object[] {valueToConvert});
        }
    }
}
