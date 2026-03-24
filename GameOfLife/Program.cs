using System;
using System.IO;
using GameOfLife.Core;
using GameOfLife.Rules;
using GameOfLife.Visualization;
using GameOfLife.Patterns.Decorators;
using GameOfLife.Patterns.Adapters;
using GameOfLife.Patterns.Factories;
using GameOfLife.IO;

namespace GameOfLife
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("=== Расширяемый симулятор 'Жизни' ===");
            Console.WriteLine();

            Field baseField;
            string inputFile = args.Length > 0 ? args[0] : null;
                
            if (inputFile != null && File.Exists(inputFile))
            {
                Console.WriteLine($"Загружаем начальную конфигурацию из файла: {inputFile}");
                IFieldFormatAdapter adapter = new PlaintextFormatAdapter();
                baseField = adapter.LoadFromFile(inputFile);
                Console.WriteLine($"Размер поля из файла: {baseField.Width}x{baseField.Height}");
            }
            else
            {
                Console.WriteLine("Создаем случайное поле (80x20, плотность 4)");
                IFieldFactory factory = new RandomFieldFactory(4);
                baseField = factory.CreateField(80, 20);
                Console.WriteLine($"Создано поле: {baseField.Width}x{baseField.Height}");
            }
            Console.WriteLine($"Начальное состояние: {baseField.CountAliveCells()} живых клеток");

            Console.WriteLine("1. Добавляем тороидальные границы");
            ToroidalDecorator toroidalDecorator = new ToroidalDecorator(baseField);
            Console.WriteLine("2. Добавляем учет возраста клеток");
            AgingDecorator agingDecorator = new AgingDecorator(toroidalDecorator);
            Console.WriteLine("3. Добавляем сбор статистики");
            StatisticsDecorator statsDecorator = new StatisticsDecorator(agingDecorator);

            Field field = statsDecorator;
            StatisticsDecorator statsRef = statsDecorator;
            AgingDecorator agingRef = agingDecorator;

            ILifeRule rule;
            Console.WriteLine("\nВыберите правило игры:");
            Console.WriteLine("  1. Классическое правило Конвея (23/3)");
            Console.WriteLine("  2. Правило HighLife (23/36)");
            Console.WriteLine("  3. Пользовательское правило (34 Life)");
            Console.Write("Ваш выбор (1-3): ");
            
            var ruleChoice = Console.ReadLine();
            rule = ruleChoice switch
            {
                "2" => new HighLifeRule(),
                "3" => new CustomRule(),
                _ => new ConwayRule()
            };
            INeighborhoodStrategy neighborhood = new NeighborhoodStrategy();
            var simulation = new Simulation(field, rule, neighborhood);
            simulation.Start();
            IVisualizer consoleVisualizer = new ConsoleVisualizer();
            IVisualizer fileVisualizer = new FileVisualizer("final_state.txt");

            Console.WriteLine("\nЗапуск симуляции...");
            Console.WriteLine("Нажмите любую клавишу для следующего шага, 'q' для выхода");
            Console.ReadLine();
            
            int step = 0;
            const int maxSteps = 300;
            while (true)
            {
                consoleVisualizer.Visualize(field);
                Console.Title = $"Шаг {step + 1} | Поколение: {simulation.CurrentGeneration + 1}";
                consoleVisualizer.Visualize(field);
                
                Console.WriteLine($"\nШаг {step + 1}, Поколение {simulation.CurrentGeneration + 1}");
                Console.WriteLine($"Живых клеток: {field.CountAliveCells()}");
                
                var key = Console.ReadKey(intercept: true);
                if (key.KeyChar == 'q' || key.KeyChar == 'Q' || key.KeyChar == 'й' || key.KeyChar == 'Й')
                    break;
                    
                simulation.NextStep();
                step++;
                if (step >= maxSteps)
                {
                    Console.WriteLine($"\nДостигнут предел в {maxSteps} шагов");
                    break;
                }
            }
            Console.WriteLine("\nСохранение результатов...");

            fileVisualizer.Visualize(field);

            FieldLoader.SaveToFile(field, "final_field.txt");
            
            statsDecorator.PrintStatistics();
            statsDecorator.SaveStatisticsToFile("statistics.csv");
            Console.WriteLine("Статистика сохранена в statistics.csv");

            Console.WriteLine("\nВозраст клеток (центральная область 5x5):");
            int centerX = field.Width / 2;
            int centerY = field.Height / 2;
            
            for (int y = centerY - 2; y <= centerY + 2; y++)
            {
                for (int x = centerX - 2; x <= centerX + 2; x++)
                {
                    if (x >= 0 && x < field.Width && y >= 0 && y < field.Height)
                    {
                        int age = agingDecorator.GetCellAge(x, y);
                        Console.Write(age > 0 ? $"{age,3}" : "  .");
                    }
                }
                Console.WriteLine();
            }
            
            Console.WriteLine("\n=== Симуляция завершена ===");
            Console.WriteLine("Созданные файлы:");
            Console.WriteLine("  - final_state.txt - итоговое состояние");
            Console.WriteLine("  - final_field.txt - поле в текстовом формате");
            Console.WriteLine("  - statistics.csv - статистика по шагам");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}