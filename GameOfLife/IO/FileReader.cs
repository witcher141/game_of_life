using GameOfLife.Core;
namespace GameOfLife.IO
{
    public static class FileReader
    {
        public static string[] ReadFieldFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Файл не найден: {path}");
                
            return File.ReadAllLines(path);
        }
        
        public static void WriteFieldFile(Field field, string path)
        {
            using var writer = new StreamWriter(path);
            for (int y = 0; y < field.Height; y++)
            {
                for (int x = 0; x < field.Width; x++)
                    writer.Write(field.GetCell(x, y) ? '*' : '.');
                writer.WriteLine();
            }
        }
    }
}