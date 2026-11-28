using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace FilesSearcher.Extensions
{
    public static class NumbersExtensions
    {
        public static long MegabytesToBytes(this long mb)
        {
            return mb * 1024L * 1024L;
        }
    }
}
