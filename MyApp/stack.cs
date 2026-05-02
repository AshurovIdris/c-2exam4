// using System;
// public class Stack<T>
// {
//     private List<T> _list = new List<T>();
//     public void Push(T item)
//     {
//         _list.Add(item);
//     }
//     public T Pop()
//     {
//         if (_list.Count == 0)
//             throw new Exception("Stack holi ast");
//         T last = _list[_list.Count - 1];
//         _list.RemoveAt(_list.Count - 1);
//         return last;
//     }
//     public T Peek()
//     {
//         if (_list.Count == 0)
//             throw new Exception("Stack holi ast");
//         return _list[_list.Count - 1];
//     }
// }
// public class Program
// {
//     public Program()
//     {
//         try
//         {
//             Stack<int> s = new Stack<int>();
//             s.Push(10);
//             s.Push(20);

//             Console.WriteLine(s.Peek());
//             Console.WriteLine(s.Pop());
//             Console.WriteLine(s.Pop());

//             Console.WriteLine(s.Pop());
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine(ex.Message);
//         }
//     }
// }