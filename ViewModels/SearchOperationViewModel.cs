using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.WinUI;
using FilesSearcher.Interop;
using FilesSearcher.Models;
using FilesSearcher.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Windows.Storage;
using Windows.Storage.FileProperties;
using Windows.Storage.Streams;

namespace FilesSearcher.ViewModels
{
    public sealed class SearchOperationViewModel : ObservableObject
    {
        public FileSearchOperation Operation { get; }
        public BitmapSource? Thumbnail
        {
            get
            {
                if (field == null)
                {
                    Task.Run(SetThumbnailAsync);
                }
                return field;
            }
            private set { SetProperty(ref field, value); }
        }

        public SearchOperationViewModel(FileSearchOperation operation)
        {
            Operation = operation;
        }

        private static SemaphoreSlim _semaphore = new SemaphoreSlim(4);
        private async Task SetThumbnailAsync()
        {
            if (string.IsNullOrWhiteSpace(Operation.ResultFilePath) || !File.Exists(Operation.ResultFilePath))
            {
                return;
            }

            await _semaphore.WaitAsync();

            System.IO.FileAttributes attributes = File.GetAttributes(Operation.ResultFilePath);
            if ((attributes & System.IO.FileAttributes.Hidden) != 0 || (attributes & System.IO.FileAttributes.System) != 0)
            {
                using Bitmap bitmap = Icon.ExtractAssociatedIcon(Operation.ResultFilePath)!.ToBitmap();
                using MemoryStream stream = new MemoryStream();

                bitmap.Save(stream, ImageFormat.Png);
                stream.Position = 0;

                await App.DispatcherQueue.EnqueueAsync(async () => 
                {
                    Thumbnail = new BitmapImage();
                    await Thumbnail.SetSourceAsync(stream.AsRandomAccessStream());
                });
            }
            else
            {
                StorageFile file = await StorageFile.GetFileFromPathAsync(Operation.ResultFilePath);
                await CommonAsyncMethods.RetryTask<COMException>(async () =>
                {
                    StorageItemThumbnail thumbnail = await file.GetThumbnailAsync(ThumbnailMode.ListView, 32);                
                    if (thumbnail != null)
                    {
                        await App.DispatcherQueue.EnqueueAsync(async () =>
                        {
                            Thumbnail = new BitmapImage();
                            await Thumbnail.SetSourceAsync(thumbnail);
                        }, DispatcherQueuePriority.Low);
                    }
                }, 5, 100, e => (uint)e.HResult == 0x8000000A);
            }

            _semaphore.Release();
        }
    }
}
