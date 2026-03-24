namespace GameOfLife.Core
{
    public interface INeighborhoodStrategy
    {
        int CountNeighbours(Field field, int x, int y);
    }
}