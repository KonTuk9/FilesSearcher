using System;
using System.Collections.Generic;
using System.Text;

namespace FilesSearcher.Threading
{
    public static class CommonAsyncMethods
    {
        /// <summary>
        /// Represents a method which retry task several times when fail
        /// </summary>
        /// <typeparam name="TException">Exception to catch</typeparam>
        /// <param name="task">Task to execute</param>
        /// <param name="retryCount">Count of retries until throwing exception</param>
        /// <param name="delay">Delay between retries</param>
        /// <param name="exceptionDetails">Catch exception condition</param>
        /// <returns></returns>
        public static async Task RetryTask<TException>(Func<Task> task, int retryCount, int delay, Func<TException, bool>? exceptionDetails = null) where TException : Exception
        {
            for (int i = 0; i < retryCount; i++)
            {
                try
                {
                    await task();
                    break;
                }
                catch (TException exception) when (exceptionDetails == null || exceptionDetails(exception))
                {
                    if (i == retryCount - 1)
                    {
                        throw;
                    }
                    await Task.Delay(delay);
                }
            }
        }
    }
}
