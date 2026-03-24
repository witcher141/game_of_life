using GameOfLife.Core;

namespace GameOfLife.Visualization
{
    public class ConsoleVisualizer : IVisualizer
    {
        public void Visualize(Field field)
        {
            Console.Clear();
            Console.WriteLine("=== ТЕКУЩЕЕ ПОЛЕ ===");
            Console.WriteLine();
            for (int y = 0; y < field.Height; y++)
            {
                var line = new char[field.Width];
                for (int x = 0; x < field.Width; x++)
                    line[x] = field.GetCell(x, y) ? '*' : '.';
                Console.WriteLine(line);
            }
        }
    }
}