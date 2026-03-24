using GameOfLife.Core;

namespace GameOfLife.Patterns.Decorators
{
    public class ToroidalDecorator : FieldDecorator
    {
        public ToroidalDecorator(Field field) : base(field)
        {
        }

        public override bool GetCell(int x, int y)
        {
            int wrappedX = (x % Width + Width) % Width;
            int wrappedY = (y % Height + Height) % Height;
            
            return _field.GetCell(wrappedX, wrappedY);
        }
        public override void SetCell(int x, int y, bool state)
        {
            int wrappedX = (x % Width + Width) % Width;
            int wrappedY = (y % Height + Height) % Height;
            
            _field.SetCell(wrappedX, wrappedY, state);
        }
        
    }
}