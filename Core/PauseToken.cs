using System.Threading;

namespace Exam_ШС.Core
{
    public class PauseToken
    {
        private readonly ManualResetEventSlim _pauseEvent = new(true);

        public void Pause()
        {
            _pauseEvent.Reset();
        }

        public void Resume()
        {
            _pauseEvent.Set();
        }

        public void WaitIfPaused()
        {
            _pauseEvent.Wait();
        }
    }
}