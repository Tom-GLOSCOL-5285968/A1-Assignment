using System;
using System.Collections.Generic;
using System.Linq;

namespace Studio.Common
{
	// Token: 0x02000009 RID: 9
	public static class StringUtility
	{
		public static string[] SplitIntoLinesNoMarkup(string str)
        {
            if (str == null)
                return null;

            return str.Split(
                s_NewLineCharacters,
                StringSplitOptions.RemoveEmptyEntries);
        }

        public static IEnumerable<string> SplitIntoLines(string str)
        {
            if (str == null)
                yield break;

            int start = 0;

            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == '\n')
                {
                    yield return str.Substring(start, i - start);
                    start = i + 1;
                }
            }

            if (start < str.Length)
                yield return str.Substring(start);
        }

        public static string[] SplitIntoAllLines(string str)
        {
            return SplitIntoLines(str).ToArray();
        }

        public static int Split(
            this ReadOnlySpan<char> span,
            char delimiter,
            StringSplitOptions options,
            Span<Range> result)
        {
            int resultCount = 0;
            int start = 0;

            for (int i = 0; i < span.Length; i++)
            {
                if (span[i] == delimiter)
                {
                    if (options == StringSplitOptions.None || start != i)
                    {
                        result[resultCount++] = new Range(start, i);
                    }

                    start = i + 1;
                }
            }

            if (options == StringSplitOptions.None || start != span.Length)
            {
                result[resultCount++] = new Range(start, span.Length);
            }

            return resultCount;
        }

        private static readonly string[] s_NewLineCharacters =
        {
            "\n",
            "\r\n"
        };
	}
}
