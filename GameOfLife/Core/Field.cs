using GameOfLife.Core;

namespace GameOfLife.Core
{
    public class Field
    {
        private bool[,] cells;
        public int Width { get; }
        public int Height { get; }

        public Field(int width, int height)
        {
            Width = width;
            Height = height;
            cells = new bool[width, height];
        }

        public Field(bool[,] initialCells)
        {
            Width = initialCells.GetLength(0);
            Height = initialCells.GetLength(1);
            cells = initialCells;
        }
        public virtual bool GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return false;
            return cells[x, y];
        }
        
        public virtual void SetCell(int x, int y, bool state)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
                cells[x, y] = state;
        }

        public virtual void Step(ILifeRule rule, INeighborhoodStrategy neighborhood)
        {
            if (rule == null) throw new Exception(nameof(rule));
            if (neighborhood == null) throw new Exception(nameof(neighborhood));
            
            var newCells = new bool[Width, Height];
            
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    int neighbours = neighborhood.CountNeighbours(this, x, y);
                    bool isAlive = GetCell(x, y);
                    newCells[x, y] = rule.ShouldCellLive(neighbours, isAlive);
                }
            }
            
            cells = newCells;
        }

        public virtual int CountAliveCells()
        {
            int count = 0;
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (cells[x, y]) count++;
            return count;
        }
        
        public Field Clone()
        {
            var clone = new Field(Width, Height);
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    clone.SetCell(x, y, cells[x, y]);
            return clone;
        }
    }
}