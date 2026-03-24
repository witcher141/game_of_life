using GameOfLife.Core;

namespace GameOfLife.Patterns.Decorators
{
    public abstract class FieldDecorator : Field
    {
        protected readonly Field _field;

        protected FieldDecorator(Field field) : base(field.Width, field.Height)
        {
            _field = field;
        }

        public override bool GetCell(int x, int y) => _field.GetCell(x, y);
        
        public override void SetCell(int x, int y, bool state) => _field.SetCell(x, y, state);
        
        public override void Step(ILifeRule rule, INeighborhoodStrategy neighborhood)
            => _field.Step(rule, neighborhood);
        
        public override int CountAliveCells() => _field.CountAliveCells();
    }
}