using System;

namespace exam_4;

public class Stack1<T>
{
    List<T> values = [];
    public void Push1(T t)
    {
        values.Add(t);
    }
    public void Pop1()
    {
        if (values.Count() == 0)
        {
            System.Console.WriteLine("Empty!");
            return;
        }
        else
        {
            System.Console.WriteLine(values[values.Count - 1]);
            values.Remove(values[values.Count - 1]);
            return;
        }
    }
    public void Peek1()
    {
        if (values.Count() == 0)
        {
            System.Console.WriteLine("Empty!");
            return;
        }
        else
        {
            System.Console.WriteLine(values[values.Count - 1]);
            return;
        }
    }
}
