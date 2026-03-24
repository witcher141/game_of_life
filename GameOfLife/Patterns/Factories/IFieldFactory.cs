using GameOfLife.Core;
namespace GameOfLife.Patterns.Factories
{
    public interface IFieldFactory
    {
        Field CreateField(int width, int height);
    }
}