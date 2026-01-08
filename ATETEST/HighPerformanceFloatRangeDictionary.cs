using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATETEST
{
    public class HighPerformanceFloatRangeDictionary<T>
    {
        private readonly List<RangeEntry> _entries = new List<RangeEntry>();

        private struct RangeEntry
        {
            public float Start;
            public float End;
            public T Value;
        }

        public void Add(float start, float end, T value)
        {
            if (start > end)
                throw new ArgumentException("Start cannot be greater than end");

            _entries.Add(new RangeEntry { Start = start, End = end, Value = value });
        }

        public T this[float index]
        {
            get
            {
                if (TryGetValue(index, out T value))
                    return value;
                throw new KeyNotFoundException($"The index {index} was not found in any range.");
            }
        }

        public bool TryGetValue(float index, out T value)
        {
            // 按添加顺序查找，返回第一个匹配的范围
            foreach (var entry in _entries)
            {
                if (index >= entry.Start && index <= entry.End)
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default(T);
            return false;
        }












    }
}
