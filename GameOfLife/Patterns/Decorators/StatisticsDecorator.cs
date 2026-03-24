using System.Collections.Generic;
using GameOfLife.Core;

namespace GameOfLife.Patterns.Decorators
{
    public class StatisticsDecorator : FieldDecorator
    {
        private List<int> _aliveHistory = new List<int>();
        private int _maxAlive = 0;
        private int _totalAlive = 0;
        
        public StatisticsDecorator(Field field) : base(field)
        {
        }
        
        public override void Step(ILifeRule rule, INeighborhoodStrategy neighborhood)
        {
            int aliveBefore = this.CountAliveCells();
            _aliveHistory.Add(aliveBefore);
            _maxAlive = Math.Max(_maxAlive, aliveBefore);
            _totalAlive += aliveBefore;

            base.Step(rule, neighborhood);
        }
        
        public void PrintStatistics()
        {
            Console.WriteLine("=== Статистика симуляции ===");
            Console.WriteLine($"Всего шагов: {_aliveHistory.Count}");
            Console.WriteLine($"Максимум живых клеток: {_maxAlive}");
            Console.WriteLine($"Среднее живых клеток: {_totalAlive / (double)_aliveHistory.Count:2}");
            

            for (int i = 0; i < _aliveHistory.Count; i++)
            {
                Console.WriteLine($"Шаг {i + 1}: {_aliveHistory[i]} живых клеток");
            }
        }
        
        public void SaveStatisticsToFile(string filePath)
        {
            using var writer = new StreamWriter(filePath);
            writer.WriteLine("Step,AliveCells");
            for (int i = 0; i < _aliveHistory.Count; i++)
            {
                writer.WriteLine($"{i},{_aliveHistory[i]}");
            }
        }
    }
}