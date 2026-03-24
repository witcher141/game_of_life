namespace GameOfLife.Rules
{
    public class CustomRule : ILifeRule
    {
        public bool ShouldCellLive(int neighboursCount, bool isAlive)
        {
            return neighboursCount == 3 || neighboursCount == 4;
        }
    }
}