namespace DemoApp.Common;

public class SimpleStack<V> : IStackReader<V>
{
   class Node
    {
        internal V entry;

        internal Node below;

        internal Node Seek(int pos)
        {
            return pos == 0 ? this : below.Seek(pos - 1);
        }
    }

    private Node top;

    public void Push(V item)
    {
        top = new Node { entry = item, below = top };
    }

    public V Pop()
    {
        V item = top.entry;
        top = top.below;
        return item;
    }

    public bool Empty()
    {
        return top is null;
    }

    public struct Enumerator(SimpleStack<V> source)
    {
        private Node next = source.top;

        public V Current { get; private set; }

        public bool MoveNext()
        {
            if(next is not null)
            {
                Current = next.entry;
                next = next.below;
                return true;
            }
            return false;
        }
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    //indexer - is a parameterized property with name 'this' 
    //which accepts parameter in [] (like an array) to provide
    //access to a specific value with this instance
    public V this[int index]
    {
        get { return top.Seek(index).entry; }
        set { top.Seek(index).entry = value ;}
    }

}