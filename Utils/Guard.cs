using System;
using System.Threading;

namespace Exam_ШС.Utils
{
    public class SingleInstanceGuard
    {
        private static Mutex? _mutex;
        private const string MutexName = "ForbiddenWordScanner_Unique_Mutex";

        public static bool TryAcquire()
        {
            bool createdNew;

            _mutex = new Mutex(true, MutexName, out createdNew);

            return createdNew;
        }
    }
}