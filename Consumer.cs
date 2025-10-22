using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace os_lab1
{
    public class Consumer
    {
        private readonly SynchronizedStack<string> buffer;
        private readonly Random random = new Random();
        private Thread thread;
        private bool running;
        private bool paused;

        public event Action<string> OnConsumed;

        public Consumer(SynchronizedStack<string> buffer)
        {
            this.buffer = buffer;
        }

        public void Start()
        {
            running = true;
            thread = new Thread(Work);
            thread.IsBackground = true;
            thread.Start();
        }

        public void Stop() => running = false;
        public void Pause() => paused = true;
        public void Resume() => paused = false;

        private void Work()
        {
            while (running)
            {
                if (paused) { Thread.Sleep(200); continue; }

                if (buffer.TryPop(out string msg))
                {
                    string final = msg + " + завершено";
                    OnConsumed?.Invoke(final);
                }

                Thread.Sleep(random.Next(800, 1500));
            }
        }
    }
}
