using GameOfLife.Core;
namespace GameOfLife.Patterns.Factories
{
    public class RandomFieldFactory : IFieldFactory
    {
        private readonly int _density;
        
        public RandomFieldFactory(int density = 5) => _density = density;
        
        public Field CreateField(int width, int height)
        {
            var field = new Field(width, height);
            Random random = new Random();
            
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    field.SetCell(x, y, random.Next(_density) == 0);
                    
            return field;
        }
    }
}