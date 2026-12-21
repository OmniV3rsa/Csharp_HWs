using System;

namespace Task3
{
    public class MyList<T>
    {
        private T[] _buffer;
        private int _size;
        private int _capacity;

        public MyList()
        {
            _capacity = 4;
            _buffer = new T[_capacity];
            _size = 0;
        }

        public MyList(int cap)
        {
            if (cap <= 0)
            {
                throw new ArgumentException("Размер буфера должен быть больше 0");
            }
            _capacity = cap;
            _buffer = new T[_capacity];
            _size = 0;
        }

        public int Size
        {
            get { return _size; }
        }

        public int Capacity
        {
            get { return _capacity; }
            set
            {
                if (value < _size || value <= 0)
                {
                    throw new ArgumentOutOfRangeException("Новая вместимость не может быть меньше текущего размера или <= 0");
                }
                if (value == _capacity)
                {
                    return;
                }

                T[] newBuffer = new T[value];
                for (int i = 0; i < _size; i++)
                {
                    newBuffer[i] = _buffer[i];
                }
                _buffer = newBuffer;
                _capacity = value;
            }
        }

        public T this[int idx]
        {
            get
            {
                if (idx < 0 || idx >= _size)
                {
                    throw new IndexOutOfRangeException("Индекс вне границ списка");
                }
                return _buffer[idx];
            }
            set
            {
                if (idx < 0 || idx >= _size)
                {
                    throw new IndexOutOfRangeException("Индекс вне границ списка");
                }
                _buffer[idx] = value;
            }
        }

        public void Add(T el)
        {
            if (_size == _capacity)
            {
                Capacity = _capacity * 2;
            }
            _buffer[_size] = el;
            _size++;
        }

        public void Erase(int idx)
        {
            if (idx < 0 || idx >= _size)
            {
                throw new IndexOutOfRangeException("Индекс вне границ списка");
            }

            for (int i = idx; i < _size - 1; i++)
            {
                _buffer[i] = _buffer[i + 1];
            }
            _size--;
            _buffer[_size] = default;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            MyList<int> list = new MyList<int>();
            list.Add(10);
            list.Add(20);
            list.Add(30);
            list.Add(40);
            list.Add(50);

            Console.WriteLine($"Size: {list.Size}, Capacity: {list.Capacity}");

            list.Erase(1);
            for (int i = 0; i < list.Size; i++)
            {
                Console.WriteLine(list[i]);
            }
        }
    }
}