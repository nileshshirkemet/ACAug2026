namespace DemoApp.Common;

public class SimpleStack<V> : IStackReader<V>
{
    //nested class - can only refer to static members of outer class
    class Node
    {
        internal V entry;

        internal Node below;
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

}