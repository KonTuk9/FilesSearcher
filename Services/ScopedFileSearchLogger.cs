using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using FilesSearcher.Abstractions;
using FilesSearcher.Models;
using Microsoft.Extensions.DependencyInjection;
using WinRT;

namespace FilesSearcher.Services
{
    public class ScopedFileSearchLogger : ILogger<FileSearchLog>
    {
        private IMessenger _messenger;
        private bool _closed;

        public ScopedFileSearchLogger(IMessenger messenger)
        {
            _messenger = messenger;
        }

        public void Log(FileSearchLog message)
        {
            if (!_closed)
            {
                _messenger.Send(message);
            }
        }

        public void Close()
        {
            _closed = true;
        }

        public static ScopedFileSearchLogger Open()
        {
            return App.ServiceProvider.GetRequiredService<ILogger<FileSearchLog>>().As<ScopedFileSearchLogger>();
        }
    }
}
