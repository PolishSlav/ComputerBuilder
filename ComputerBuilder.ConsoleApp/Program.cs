using ComputerBuilder.Library;
using ComputerBuilder.Library.Builders;
using ComputerBuilder.Library.Interfaces;

namespace ComputerBuilder.ConsoleApp
{
    /// <summary>
    /// Консольний застосунок для демонстрації роботи патерну Builder
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Отримання єдиного екземпляру LibraryManager (Singleton)
            var libraryManager = LibraryManager.Instance;

            Console.WriteLine("СИСТЕМА КОНФІГУРАЦІЇ КОМП'ЮТЕРІВ - ПАТЕРН BUILDER");

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BuildGamingComputer();
                        break;
                    case "2":
                        BuildOfficeComputer();
                        break;
                    case "3":
                        BuildWorkstationComputer();
                        break;
                    case "4":
                        BuildBudgetComputer();
                        break;
                    case "5":
                        BuildCustomComputer();
                        break;
                    case "6":
                        ShowStatistics();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\nДякуємо за використання системи! До побачення!");
                        break;
                    default:
                        Console.WriteLine("\nНевірний вибір! Спробуйте ще раз.\n");
                        break;
                }

                if (running && choice != "6")
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n┌─────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│                    ГОЛОВНЕ МЕНЮ                             │");
            Console.WriteLine("├─────────────────────────────────────────────────────────────┤");
            Console.WriteLine("│  1. Зібрати ігровий комп'ютер                               │");
            Console.WriteLine("│  2. Зібрати офісний комп'ютер                               │");
            Console.WriteLine("│  3. Зібрати робочу станцію                                  │");
            Console.WriteLine("│  4. Зібрати бюджетний комп'ютер                             │");
            Console.WriteLine("│  5. Демонстрація різних варіантів збірки                    │");
            Console.WriteLine("│  6. Показати статистику                                     │");
            Console.WriteLine("│  0. Вихід                                                   │");
            Console.WriteLine("└─────────────────────────────────────────────────────────────┘");
            Console.Write("\nВаш вибір: ");
        }

        static void BuildGamingComputer()
        {
            Console.WriteLine("\nЗБІРКА ІГРОВОГО КОМП'ЮТЕРА");

            var director = new ComputerAssemblyDirector();
            var builder = new GamingComputerBuilder();

            director.SetBuilder(builder);

            Console.WriteLine("Встановлення процесора...");
            Thread.Sleep(300);
            builder.BuildProcessor();

            Console.WriteLine("Встановлення материнської плати...");
            Thread.Sleep(300);
            builder.BuildMotherboard();

            Console.WriteLine("Встановлення оперативної пам'яті...");
            Thread.Sleep(300);
            builder.BuildRAM();

            Console.WriteLine("Встановлення накопичувачів...");
            Thread.Sleep(300);
            builder.BuildStorage();

            Console.WriteLine("Встановлення відеокарти...");
            Thread.Sleep(300);
            builder.BuildGraphicsCard();

            Console.WriteLine("Встановлення блоку живлення...");
            Thread.Sleep(300);
            builder.BuildPowerSupply();

            Console.WriteLine("Встановлення корпусу...");
            Thread.Sleep(300);
            builder.BuildCase();

            Computer computer = builder.GetComputer();
            LibraryManager.Instance.RegisterComputerBuilt();

            Console.WriteLine("\nЗбірка завершена!\n");
            Console.WriteLine(computer.GetSpecifications());
        }

        static void BuildOfficeComputer()
        {
            Console.WriteLine("\nЗБІРКА ОФІСНОГО КОМП'ЮТЕРА");

            var director = new ComputerAssemblyDirector();
            var builder = new OfficeComputerBuilder();

            director.SetBuilder(builder);
            director.ConstructFullComputer();

            Computer computer = builder.GetComputer();
            LibraryManager.Instance.RegisterComputerBuilt();

            Console.WriteLine("Збірка завершена!\n");
            Console.WriteLine(computer.GetSpecifications());
        }

        static void BuildWorkstationComputer()
        {
            Console.WriteLine("\nЗБІРКА ПРОФЕСІЙНОЇ РОБОЧОЇ СТАНЦІЇ");

            var director = new ComputerAssemblyDirector();
            var builder = new WorkstationComputerBuilder();

            director.SetBuilder(builder);
            director.ConstructFullComputer();

            Computer computer = builder.GetComputer();
            LibraryManager.Instance.RegisterComputerBuilt();

            Console.WriteLine("Збірка завершена!\n");
            Console.WriteLine(computer.GetSpecifications());
        }

        static void BuildBudgetComputer()
        {
            Console.WriteLine("\nЗБІРКА БЮДЖЕТНОГО КОМП'ЮТЕРА");

            var director = new ComputerAssemblyDirector();
            var builder = new BudgetComputerBuilder();

            director.SetBuilder(builder);
            director.ConstructFullComputer();

            Computer computer = builder.GetComputer();
            LibraryManager.Instance.RegisterComputerBuilt();

            Console.WriteLine("Збірка завершена!\n");
            Console.WriteLine(computer.GetSpecifications());
        }

        static void BuildCustomComputer()
        {
            Console.WriteLine("\nДЕМОНСТРАЦІЯ РІЗНИХ ВАРІАНТІВ ЗБІРКИ");

            var director = new ComputerAssemblyDirector();

            // Варіант 1: Повна конфігурація
            Console.WriteLine("Варіант 1: Повна конфігурація ігрового комп'ютера\n");
            var gamingBuilder = new GamingComputerBuilder();
            director.SetBuilder(gamingBuilder);
            director.ConstructFullComputer();
            Computer fullComputer = gamingBuilder.GetComputer();
            Console.WriteLine(fullComputer.GetSpecifications());
            LibraryManager.Instance.RegisterComputerBuilt();

            // Варіант 2: Мінімальна конфігурація
            Console.WriteLine("\nВаріант 2: Мінімальна конфігурація (інтегрована графіка)\n");
            var budgetBuilder = new BudgetComputerBuilder();
            director.SetBuilder(budgetBuilder);
            director.ConstructMinimalComputer();
            Computer minimalComputer = budgetBuilder.GetComputer();
            Console.WriteLine(minimalComputer.GetSpecifications());
            Console.WriteLine($"Комплектність: {(minimalComputer.IsComplete() ? "Повна" : "Неповна")}");
            LibraryManager.Instance.RegisterComputerBuilt();

            // Варіант 3: Тестовий стенд
            Console.WriteLine("\nВаріант 3: Тестовий стенд (без корпусу)\n");
            var testBuilder = new WorkstationComputerBuilder();
            director.SetBuilder(testBuilder);
            director.ConstructTestBenchComputer();
            Computer testComputer = testBuilder.GetComputer();
            Console.WriteLine(testComputer.GetSpecifications());
            Console.WriteLine($"Комплектність: {(testComputer.IsComplete() ? "Повна" : "Неповна")}");
            LibraryManager.Instance.RegisterComputerBuilt();
        }

        static void ShowStatistics()
        {
            Console.WriteLine("\nСТАТИСТИКА РОБОТИ СИСТЕМИ");
            Console.WriteLine(LibraryManager.Instance.GetStatistics());
        }
    }
}