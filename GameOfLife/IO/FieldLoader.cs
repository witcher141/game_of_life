using GameOfLife.Core;
using GameOfLife.Patterns.Factories;
using GameOfLife.Patterns.Adapters;

namespace GameOfLife.IO
{
    public static class FieldLoader
    {
        public static Field LoadFromFile(string filePath, int width, int height)
        {
            var factory = new FileFieldFactory(filePath);
            return factory.CreateField(width, height);
        }
        
        public static Field LoadFromFileWithAdapter(string filePath)
        {
            var adapter = new PlaintextFormatAdapter();
            return adapter.LoadFromFile(filePath);
        }
        
        public static Field CreateRandom(int width, int height, int density = 5)
        {
            var factory = new RandomFieldFactory(density);
            return factory.CreateField(width, height);
        }
        
        public static void SaveToFile(Field field, string filePath)
        {
            var adapter = new PlaintextFormatAdapter();
            adapter.SaveToFile(field, filePath);
        }
    }
}