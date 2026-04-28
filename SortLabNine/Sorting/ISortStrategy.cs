using SortLabNine.Models;

namespace SortLabNine.Sorting
{
    public interface ISortStrategy
    {
        SortResult Sort(int[] array); 
        string Name { get; }
    }
}