namespace GameOfLife.Core;
public class NeighborhoodStrategy : INeighborhoodStrategy
    {
        public int CountNeighbours(Field field, int x, int y)
        {
            int count = 0;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    
                    int nx = x + dx;
                    int ny = y + dy;
                    
                    if (field.GetCell(nx, ny))
                        count++;
                }
            }
            return count;
        }
    }