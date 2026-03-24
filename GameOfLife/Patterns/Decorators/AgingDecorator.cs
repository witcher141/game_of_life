using GameOfLife.Core;

namespace GameOfLife.Patterns.Decorators
{
    public class AgingDecorator : FieldDecorator
    {
        private int[,] _ages;
        
        public AgingDecorator(Field field) : base(field)
        {
            _ages = new int[field.Width, field.Height];
        }
        
        public int GetCellAge(int x, int y) => _ages[x, y];
        
        public override void SetCell(int x, int y, bool state)
        {
            _field.SetCell(x, y, state);
            if (!state)
                _ages[x, y] = 0;
        }
        
        public override void Step(ILifeRule rule, INeighborhoodStrategy neighborhood)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (_field.GetCell(x, y))
                        _ages[x, y]++;
                }
            }
            base.Step(rule, neighborhood);
        }
    }
}
