using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace os_lab1
{
    public class Producer
    {
        private readonly SynchronizedStack<string> buffer;
        private readonly Random random = new Random();
        private Thread thread;
        private bool running;
        private bool paused;

        public event Action<string> OnProduced;

        public Producer(SynchronizedStack<string> buffer)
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
            int counter = 1;
            while (running)
            {
                if (paused) { Thread.Sleep(200); continue; }

                string msg = null; 

                bool success = buffer.TryPush(() =>
                {
                    msg = $"Сообщение {counter++}";
                    return msg;
                });

                if (success)
                {
                    OnProduced?.Invoke(msg);
                }

                Thread.Sleep(random.Next(500, 1000));
            }
        }
    }
}
