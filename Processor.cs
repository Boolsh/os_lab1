using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace os_lab1
{
    public class Processor
    {
        private readonly SynchronizedStack<string> inputBuffer;
        private readonly SynchronizedStack<string> outputBuffer;
        private readonly Random random = new Random();
        private Thread thread;
        private bool running;
        private bool paused;

        public event Action<string> OnProcessed;

        public Processor(SynchronizedStack<string> inBuf, SynchronizedStack<string> outBuf)
        {
            inputBuffer = inBuf;
            outputBuffer = outBuf;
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

                if (inputBuffer.TryPop(out string msg))
                {
                    string processed = msg + " + обработано";
                    outputBuffer.TryPush(() => processed);
                    OnProcessed?.Invoke(processed);
                }

                Thread.Sleep(random.Next(700, 1200));
            }
        }
    }
}