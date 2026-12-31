using System;
using System.Threading.Tasks;

namespace Gamma.Data.Helpers
{
    public static class RetryHelper
    {
        public static void RetryOnException(int times, int delay, Action operation)
        {
            var attempts = 0;
            do
            {
                try
                {
                    attempts++;
                    operation();
                    break;
                }
                catch (Exception)
                {
                    if (attempts == times)
                    {
                        break;
                    }

                    Task.Delay(TimeSpan.FromMilliseconds(delay * attempts)).Wait();
                }
            }
            while (true);
        }
    }
}
