namespace GameOfLife.Core
{
    public class Cell
    {
        public bool IsAlive { get; set; }
        public int Age { get; private set; }
        
        public Cell(bool isAlive = false)
        {
            IsAlive = isAlive;
            Age = isAlive ? 1 : 0;
        }
        
        public void NextGeneration(bool newState)
        {
            if (newState && IsAlive)
                Age++;
            else if (newState && !IsAlive)
                Age = 1;
            else if (!newState)
                Age = 0;
            
            IsAlive = newState;
        }
        
        public override string ToString()
        {
            return IsAlive ? $"*({Age})" : ".";
        }
    }
}