using System;

namespace UnitsConverter_Bootcamp
{
    internal class Program
    {
        enum Temperature
        {
            Fahrenheit = 1,
            Celsius = 2,
            Kelvin = 3
        }

        enum Distance
        {
            Metro = 1,
            Kilometro = 2,
            Centimetro = 3
        }

        enum Potence
        {
            Decimal = 1,
            Binario = 2,
            Octal = 3
        }

        static void Main(string[] args)
        {
            MainMenu();
        }

        static void MainMenu()
        {
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("Bienvenido al Sistema de Conversion de Unidades");
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine("Opciones:\n");
            Console.WriteLine("1. Temperatura\n2. Distancia\n3. Potencia\n4. Salir\n");

            int opc = int.Parse(Console.ReadLine());
            if (opc == 4) Environment.Exit(0);
            Console.Clear();

            SelectionUnitsMenu(opc);

        }

        static void SelectionUnitsMenu(int unitsTypeNumber)
        {
            int i = 1;
            List<string>? units = unitsTypeNumber switch
            {
                1 => Enum.GetNames(typeof(Temperature)).ToList(),
                2 => Enum.GetNames(typeof(Distance)).ToList(),
                3 => Enum.GetNames(typeof(Potence)).ToList(),
                _ => null
            };

            Console.WriteLine("----------------------------");
            Console.WriteLine("Seleccione la primera unidad");
            foreach (var unit in units)
            {
                Console.WriteLine($"{i}. {unit.ToString()}");
                i++;
            }

            int firsUnitTypeNumber = int.Parse(Console.ReadLine());
            firsUnitTypeNumber--;
            var firsUnitType = units[firsUnitTypeNumber];
            units.Remove(firsUnitType);

            i = 1;
            Console.Clear();
            Console.WriteLine("Seleccione la segunda unidad");
            foreach (var unit in units)
            {
                Console.WriteLine($"{i}. {unit}");
            }

            int secondUnitTypeNumber = int.Parse(Console.ReadLine());
            secondUnitTypeNumber--;
            var secondUnitType = units[secondUnitTypeNumber];

            Console.WriteLine($"Escriba la cantidad de {firsUnitType} para convertir a {secondUnitType}");
            string valueToConvert = Console.ReadLine()!; 
        }
    }
}
