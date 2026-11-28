using Microsoft.UI.Xaml.Media.Imaging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Windows.Storage;
using Windows.Storage.FileProperties;

namespace FilesSearcher.Models
{
    public enum SearchMode
    {
        Multiple = 0,
        Single = 1
    }

    public enum SearchOperationStatus
    {
        Successed,
        Cancelled,
        Failed
    }

    public record class FileSearchOperation
    {
        public string Pattern { get; }
        public DateTime Time { get; }
        public SearchOperationStatus Status { get; }
        public SearchMode Mode { get; }
        public long FilesCount { get; }
        public string ResultFilePath { get; }

        public FileSearchOperation(string pattern, string resultFilePath, DateTime time, SearchOperationStatus status, SearchMode mode, long filesCount)
        {
            Pattern = pattern;
            ResultFilePath = resultFilePath ?? string.Empty;
            Time = time; 
            Status = status; 
            FilesCount = filesCount;
            Mode = mode;
        }        
    }
}
