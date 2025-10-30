using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Computer> computers = new List<Computer>
            {
                new Computer { Code = 1, Brand = "Dell", ProcessorType = "Intel i5", ProcessorFrequency = 3.2, RAM = 8, HDD = 1000, VideoMemory = 2, Price = 800, Quantity = 25 },
                new Computer { Code = 2, Brand = "HP", ProcessorType = "Intel i7", ProcessorFrequency = 3.6, RAM = 16, HDD = 2000, VideoMemory = 4, Price = 1200, Quantity = 15 },
                new Computer { Code = 3, Brand = "Lenovo", ProcessorType = "AMD Ryzen 5", ProcessorFrequency = 3.4, RAM = 16, HDD = 1000, VideoMemory = 4, Price = 950, Quantity = 20 },
                new Computer { Code = 4, Brand = "Acer", ProcessorType = "Intel i3", ProcessorFrequency = 2.8, RAM = 4, HDD = 500, VideoMemory = 1, Price = 450, Quantity = 35 },
                new Computer { Code = 5, Brand = "Asus", ProcessorType = "AMD Ryzen 7", ProcessorFrequency = 3.8, RAM = 32, HDD = 2000, VideoMemory = 8, Price = 1500, Quantity = 10 },
                new Computer { Code = 6, Brand = "Apple", ProcessorType = "Apple M1", ProcessorFrequency = 3.2, RAM = 16, HDD = 512, VideoMemory = 8, Price = 1800, Quantity = 5 },
                new Computer { Code = 7, Brand = "MSI", ProcessorType = "Intel i9", ProcessorFrequency = 4.0, RAM = 64, HDD = 3000, VideoMemory = 12, Price = 2200, Quantity = 7 },
                new Computer { Code = 8, Brand = "HP", ProcessorType = "AMD Ryzen 5", ProcessorFrequency = 3.2, RAM = 8, HDD = 1000, VideoMemory = 2, Price = 780, Quantity = 30 }
            };

            void DisplayComputers(IEnumerable<Computer> compList, string title)
            {
                Console.WriteLine(title);
                Console.WriteLine(new string('-', 120));
                Console.WriteLine("{0,-5} {1,-10} {2,-15} {3,-8} {4,-5} {5,-8} {6,-8} {7,-8} {8,-10}",
                    "Код", "Марка", "Процессор", "Частота", "ОЗУ", "HDD", "Видео", "Цена", "Количество");
                Console.WriteLine(new string('-', 120));

                foreach (var comp in compList)
                {
                    Console.WriteLine("{0,-5} {1,-10} {2,-15} {3,-8:F1} {4,-5} {5,-8} {6,-8} {7,-8} {8,-10}",
                        comp.Code, comp.Brand, comp.ProcessorType, comp.ProcessorFrequency,
                        comp.RAM, comp.HDD, comp.VideoMemory, comp.Price, comp.Quantity);
                }
                Console.WriteLine(new string('-', 120));
                Console.WriteLine();
            }

            DisplayComputers(computers, "Исходный список компьютеров:");

            Console.Write("Введите тип процессора для поиска: ");
            string processorType = Console.ReadLine();

            var computersByProcessor = computers.Where(c => c.ProcessorType.ToLower().Contains(processorType.ToLower()));
            DisplayComputers(computersByProcessor, $"\nКомпьютеры с процессором '{processorType}':");
            Console.ReadKey();

            Console.Write("\nВведите минимальный объем ОЗУ (ГБ): ");
            int minRam = Convert.ToInt32(Console.ReadLine());
            var computersByRam = computers.Where(c => c.RAM >= minRam);
            DisplayComputers(computersByRam, $"\nКомпьютеры с ОЗУ не менее {minRam} ГБ:");
           
            Console.ReadKey();

            var computersByPrice = computers.OrderBy(c => c.Price);
            DisplayComputers(computersByPrice, "\nКомпьютеры, отсортированные по увеличению стоимости:");
            Console.ReadKey();

            Console.WriteLine("\nКомпьютеры, сгруппированные по типу процессора:");
            var computersByProcessorGroup = computers.GroupBy(c => c.ProcessorType);

            foreach (var group in computersByProcessorGroup)
            {
                DisplayComputers(group, $"Процессор: {group.Key}");
            }
            Console.ReadKey();

            var mostExpensive = computers.OrderByDescending(c => c.Price).First();
            var cheapest = computers.OrderBy(c => c.Price).First();

            Console.WriteLine("\nСамый дорогой компьютер:");
            DisplayComputers(new[] { mostExpensive }, "");

            Console.WriteLine("Самый бюджетный компьютер:");
            DisplayComputers(new[] { cheapest }, "");
            Console.ReadKey();

            bool hasMoreThan30 = computers.Any(c => c.Quantity >= 30);
            Console.WriteLine($"\nЕсть ли хотя бы один компьютер в количестве не менее 30 штук? {(hasMoreThan30 ? "Да" : "Нет")}");

            if (hasMoreThan30)
            {
                var compsWithMoreThan30 = computers.Where(c => c.Quantity >= 30);
                DisplayComputers(compsWithMoreThan30, "Компьютеры в количестве не менее 30 штук:");
            }

            Console.ReadKey();
        }
    }
}
