using GameOfLife.Core;
namespace GameOfLife.Visualization
{
    public interface IVisualizer
    {
        void Visualize(Field field);
    }
}