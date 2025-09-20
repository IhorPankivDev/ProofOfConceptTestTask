namespace TestTask.Server.Services
{
    public sealed class CircularBuffer<T>
    {
        private readonly Queue<T> _buffer;
        private readonly int _capacity;             
        public CircularBuffer(int capacity) {
            _buffer = new Queue<T>();
            _capacity = capacity;
        }

        private int _index = -1;
        private int _count = 0;

        public void Add(T item)
        {
            if(_buffer.Count == _capacity)
            {
                _buffer.Dequeue();
            }

            _buffer.Enqueue(item);
        }

        public IEnumerable<T> Snapshot()
        {
            var count = _count;

            if (count == 0) yield break;

            var start = Math.Max(0, _index - count + 1);

            var list = _buffer.ToArray();

            for (int i = 0; i < count; i++)
                yield return list[(start + i) % _buffer.Count];
        }
    }
}
