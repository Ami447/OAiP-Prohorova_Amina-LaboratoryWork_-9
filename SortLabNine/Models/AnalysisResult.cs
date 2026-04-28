using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortLabNine.Models
{
    public class AnalysisResult
    {
        public int Size { get; set; }
        public string Method { get; set; }
        public int Comparisons { get; set; }
        public int Swaps { get; set; }
        public long Time { get; set; }
    }
}
