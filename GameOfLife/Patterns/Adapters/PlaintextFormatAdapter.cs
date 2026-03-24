using System;
using System.IO;
using GameOfLife.Core;

namespace GameOfLife.Patterns.Adapters
{
    public class PlaintextFormatAdapter : IFieldFormatAdapter
    {
        public Field LoadFromFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                    throw new FileNotFoundException($"Файл не найден: {path}");

                var lines = File.ReadAllLines(path);
                
                if (lines.Length == 0)
                    throw new ArgumentException("Файл пуст");
                
                int height = lines.Length;
                int width = lines[0].Length;

                for (int i = 0; i < height; i++)
                {
                    if (lines[i].Length != width)
                        throw new ArgumentException($"Строка {i + 1} имеет длину {lines[i].Length}, а должна быть {width}");
                }

                var field = new Field(width, height);
                
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        char cellChar = lines[y][x];
                        
                        if (cellChar != '*' && cellChar != '.')
                            throw new ArgumentException(
                                $"Недопустимый символ '{cellChar}' в позиции ({x + 1}, {y + 1}). " +
                                "Допустимы только '*' (живая) и '.' (мертвая)");
                        
                        field.SetCell(x, y, cellChar == '*');
                    }
                }
                
                Console.WriteLine($"  Успешно загружено поле {width}x{height} из файла");
                return field;
            }
            catch (Exception ex) when (
                ex is FileNotFoundException || 
                ex is ArgumentException || 
                ex is IndexOutOfRangeException)
            {
                Console.WriteLine($"Ошибка загрузки файла: {ex.Message}");
                Console.WriteLine("Создаю случайное поле вместо этого...");
                throw;
            }
        }
        
        public void SaveToFile(Field field, string path)
        {
            try
            {
                using var writer = new StreamWriter(path);
                for (int y = 0; y < field.Height; y++)
                {
                    for (int x = 0; x < field.Width; x++)
                    {
                        writer.Write(field.GetCell(x, y) ? '*' : '.');
                    }
                    writer.WriteLine();
                }
                Console.WriteLine($"  Поле сохранено в файл: {path}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения в файл {path}: {ex.Message}");
                throw;
            }
        }
    }
}