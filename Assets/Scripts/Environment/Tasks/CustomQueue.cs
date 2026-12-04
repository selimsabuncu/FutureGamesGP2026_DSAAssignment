using System;

namespace Environment.Tasks
{
    public class CustomQueue<T>
    {
        private class Node
        {
            public T Data;
            public Node Next;

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node head;
        private Node tail;

        public int Count { get; private set; }

        public void Enqueue(T item)
        {
            Node newNode = new Node(item);

            if (tail == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                tail = newNode;
            }

            Count++;
        }

        public T Dequeue()
        {
            if (head == null)
            {
                throw new InvalidOperationException("Queue is empty.");
            }

            T value = head.Data;
            head = head.Next;

            if (head == null)
            {
                tail = null;
            }

            Count--;
            return value;
        }

        public void Clear()
        {
            head = null;
            tail = null;
            Count = 0;
        }
    }
}