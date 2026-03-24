using GameOfLife.Core;
namespace GameOfLife.Patterns.Factories
{
    public class FileFieldFactory : IFieldFactory
    {
        private readonly string _filePath;
        
        public FileFieldFactory(string filePath) => _filePath = filePath;
        
        public Field CreateField(int width, int height)
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException($"Файл не найден: {_filePath}");
                
            var lines = File.ReadAllLines(_filePath);
            var field = new Field(width, height);
            
            for (int y = 0; y < Math.Min(height, lines.Length); y++)
                for (int x = 0; x < Math.Min(width, lines[y].Length); x++)
                    field.SetCell(x, y, lines[y][x] == '*');
                    
            return field;
        }
    }
}