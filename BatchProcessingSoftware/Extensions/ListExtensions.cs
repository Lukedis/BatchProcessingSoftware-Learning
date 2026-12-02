using System;
using System.Collections.Generic;

namespace BatchProcessingSoftware.Extensions;

public static class ListExtensions
{
    extension<T>(IList<T> source)
    {
        public int FindIndex(Func<T, bool> predicate)
        {
            for (var i = 0; i < source.Count; i++)
                if (predicate(source[i]))
                    return i;

            return -1;
        }
    }
}