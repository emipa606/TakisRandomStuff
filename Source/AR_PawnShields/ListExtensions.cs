using System;
using System.Collections.Generic;
using System.Linq;

namespace AR_PawnShields;

public static class ListExtensions
{
    public static List<T> AsList<T>(this IEnumerable<T> enumerable)
    {
        return enumerable as List<T> ?? enumerable.ToList();
    }

    public static List<T> PopAll<T>(this ICollection<T> collection)
    {
        var result = new List<T>(collection);
        collection.Clear();
        return result;
    }

    extension<T>(List<T> list)
    {
        public int FindSequenceIndex(params Predicate<T>[] sequenceMatches)
        {
            return list.FindSequenceIndex(0, list.Count, sequenceMatches);
        }

        private int FindSequenceIndex(int startIndex, int count,
            params Predicate<T>[] sequenceMatches)
        {
            if (sequenceMatches == null)
            {
                throw new ArgumentNullException("sequenceMatches");
            }

            if (sequenceMatches.Length == 0)
            {
                throw new ArgumentException("sequenceMatches must not be empty");
            }

            if (count - sequenceMatches.Length < 0)
            {
                return -1;
            }

            count -= sequenceMatches.Length - 1;
            int num;
            for (num = list.FindIndex(startIndex, count, sequenceMatches[0]);
                 num != -1;
                 num = list.FindIndex(startIndex, count, sequenceMatches[0]))
            {
                var flag = true;
                for (var i = 1; i < sequenceMatches.Length; i++)
                {
                    if (sequenceMatches[i](list[num + i]))
                    {
                        continue;
                    }

                    flag = false;
                    break;
                }

                if (flag)
                {
                    break;
                }

                startIndex++;
                count--;
            }

            return num;
        }
    }
}