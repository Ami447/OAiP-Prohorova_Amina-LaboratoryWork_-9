using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortLabNine.Models
{
    public class SortResult
    {
        public int[] SortedArray { get; set; }
        public int Comparisons { get; set; }
        public int Swaps { get; set; }
        public long Time { get; set; }
        public List<string> Steps { get; set; } = new List<string>();

    }
}
