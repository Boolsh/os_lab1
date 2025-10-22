using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace os_lab1
{
    public class SynchronizedStack<T>
    {
        private readonly Stack<T> stack;
        private readonly int maxSize;
        private readonly object locker = new object();

        public SynchronizedStack(int size)
        {
            stack = new Stack<T>();
            maxSize = size;
        }

        public void WaitForFreeSlot()
        {
            Monitor.Enter(locker);
            try
            {
                while (stack.Count >= maxSize)
                {
                    Monitor.Wait(locker);
                }
            }
            finally
            {
                Monitor.Exit(locker);
            }
        }

        public bool TryPush(Func<T> itemFactory)
        {
            if (!Monitor.TryEnter(locker, 0))
            {
                return false;
            }

            try
            {
                if (stack.Count >= maxSize)
                {
                    return false;
                }
                T item = itemFactory();
                stack.Push(item);

                Monitor.PulseAll(locker);
                return true;
            }
            finally
            {
                Monitor.Exit(locker);
            }
        }

        public bool TryPop(out T item)
        {
            item = default(T); 

            if (!Monitor.TryEnter(locker, 0))
            {
                return false;
            }

            try
            {

                if (stack.Count == 0)
                {
                    return false; 
                }

                item = stack.Pop();

                Monitor.PulseAll(locker);
                return true;
            }
            finally
            {
                Monitor.Exit(locker);
            }
        }

        public int Count
        {
            get
            {
                Monitor.Enter(locker);
                try { return stack.Count; }
                finally { Monitor.Exit(locker); }
            }
        }

        public IEnumerable<T> GetSnapshot()
        {
            Monitor.Enter(locker);

            try { return new List<T>(stack); }

            finally { Monitor.Exit(locker); }
        }
    }
}
