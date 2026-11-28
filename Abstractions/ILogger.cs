using System;
using System.Collections.Generic;
using System.Text;

namespace FilesSearcher.Abstractions
{
    public interface ILogger<TMessage>
    {
        void Log(TMessage message);
    }
}
