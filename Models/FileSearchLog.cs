using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections.Generic;
using System.Text;
using Windows.UI;

namespace FilesSearcher.Models
{
    public enum MessageSeverity
    {
        Default,
        Error,
        Success
    }

    public record class FileSearchLog
    {
        public string Message { get; }
        public DateTime Time { get; }
        public bool CanSelectText{ get; }
        public MessageSeverity Severity { get; }

        public FileSearchLog(string message, bool canSelectText = false, MessageSeverity severity = MessageSeverity.Default)
        {
            Message = message;
            Time = DateTime.Now;
            CanSelectText = canSelectText;
            Severity = severity;
        }
    }
}
