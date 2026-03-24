using GameOfLife.Core;

namespace GameOfLife.Visualization
{
    public class FileVisualizer : IVisualizer
    {
        private readonly string _filePath;
        
        public FileVisualizer(string filePath) => _filePath = filePath;
        
        public void Visualize(Field field)
        {
            using var writer = new StreamWriter(_filePath);
            for (int y = 0; y < field.Height; y++)
            {
                for (int x = 0; x < field.Width; x++)
                    writer.Write(field.GetCell(x, y) ? '*' : '.');
                writer.WriteLine();
            }
        }
    }
}