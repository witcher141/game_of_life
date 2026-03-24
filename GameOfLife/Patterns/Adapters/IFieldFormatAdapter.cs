using GameOfLife.Core;
using GameOfLife.Patterns.Adapters;
public interface IFieldFormatAdapter
{
    Field LoadFromFile(string path);
    void SaveToFile(Field field, string path);
}