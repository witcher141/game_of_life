public class HighLifeRule : ILifeRule
{
    public bool ShouldCellLive(int neighboursCount, bool isAlive)
        => isAlive ? (neighboursCount == 2 || neighboursCount == 3) : 
                     (neighboursCount == 3 || neighboursCount == 6);
}