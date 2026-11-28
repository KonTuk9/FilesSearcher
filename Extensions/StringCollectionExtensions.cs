using System;
using System.Collections.Generic;
using System.Text;

namespace FilesSearcher.Extensions
{
    public static class StringCollectionExtensions
    {
        public static string ToInlineString(this IList<string> collection, string separator)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < collection.Count - 1; i++)
            {
                builder.Append(collection[i]).Append(separator);
            }
            return builder.Append(collection[collection.Count - 1]).ToString();
        }
    }
}
