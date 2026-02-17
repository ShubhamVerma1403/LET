using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Koenig.Common
{
    public static class CommonExtensions
    {
        public static string ToSeparatedString(this IEnumerable<string> items, string separator = ",")
        {
            return string.Join(separator, items.ToArray());
        }

        public static string ToSeparatedString(this IEnumerable<int> items, string separator = ",")
        {
            return string.Join(separator, items.Select(s => s.ToString()).ToArray());
        }
    }
}
