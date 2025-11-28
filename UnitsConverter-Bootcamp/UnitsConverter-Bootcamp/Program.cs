using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.Reflection;
using UnitsConverter_Bootcamp.Enums;
using UnitsConverter_Bootcamp.Class;
using static UnitsConverter_Bootcamp.Class.Validations;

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
                try 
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

                    int opc = ConvertStringToInt(Console.ReadLine()!);
                    CheckNumberRange(0, unitsTypeArray.Length, opc);

                    var unitsSelectedArray = Enum.GetNames(unitsTypeArray[opc-1]);

                    if (opc != 0) SelectionUnitsMenu(unitsSelectedArray);
                    else break; 
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                    Console.ReadKey(true);
                }

            }

            Console.Clear();
            Console.WriteLine("Good bye!!!!");
        }

        static void SelectionUnitsMenu(string[] units) 
        {
            while(true)
            {
                try
                { 
                    int i = 1;

                    Console.Clear();
                    Console.WriteLine("----------------------------");
                    Console.WriteLine("   Choose the first unit");
                    Console.WriteLine("----------------------------");

                    foreach (var unit in units)
                    {
                        Console.WriteLine($"{i++}. {unit}");
                    }

                    Console.WriteLine("0. Back\n");

                    int firsUnitTypeNumber = ConvertStringToInt(Console.ReadLine()!);
                    CheckNumberRange(0, units.Length, firsUnitTypeNumber);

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

                    int secondUnitTypeNumber = ConvertStringToInt(Console.ReadLine()!);
                    CheckNumberRange(0, (int)units2.LongCount(), secondUnitTypeNumber);
                    if (secondUnitTypeNumber == 0) break;

                    secondUnitTypeNumber--;
                    var secondUnitType = units2[secondUnitTypeNumber];

                    Console.WriteLine("-------------------------------------------------------------------");
                    Console.WriteLine($"     Write the amount of {firsUnitType} for convert to {secondUnitType}");
                    Console.WriteLine("--------------------------------------------------------------------\n");
                    Console.Write("Amount:");

                    string valueToConvert = Console.ReadLine()!;
                    CheckStringIsNumber(valueToConvert, true);

                    UnitConversionMenu(firsUnitType, secondUnitType, valueToConvert);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                    Console.ReadKey(true);
                }
            }
           
        }

        static void UnitConversionMenu(string firsUnitType, string SecondUnitType,string valueToConvert)
        {
            try
            { 
                string methodName = $"Convert{firsUnitType}To{SecondUnitType}";
                Type conversionType = typeof(Conversions);

                MethodInfo conversionMethod = conversionType.GetMethod(methodName);
                Object result = conversionMethod.Invoke(null, new object[] {valueToConvert});

                Console.Clear();
                Console.WriteLine("-------------------------------------------------------------------");
                Console.WriteLine($"The result of convert {valueToConvert} {firsUnitType} to {SecondUnitType} is {result.ToString()}");
                Console.WriteLine("\nPress 0 for retur or any or tecle for exit of the application");
                Console.WriteLine("--------------------------------------------------------------------\n");

                if (Console.ReadKey().KeyChar != '0') Environment.Exit(0); 
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                Console.ReadKey(true);
            }

        }
    }
}
