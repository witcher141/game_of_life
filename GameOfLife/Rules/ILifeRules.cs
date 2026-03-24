public interface ILifeRule
{
    bool ShouldCellLive(int neighboursCount, bool isAlive);
}
