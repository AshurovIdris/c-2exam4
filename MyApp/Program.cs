//    Task1

// interface i  methodi classohay ki yane menavsian kadom methodho boshand ammo da drni amu kod nest.


// abstruct i logika kati method kor mekunnad  metavonad be kod yo ba kod bosha i tanho ya asbtruct  va constructor dorad a interface bosha constructor nadorad. yak chand interface istifoda burda meshavad.


// Task2

// static class i ya classest ki obyekt soxta nameshavad tanho static method dorad.

//   Task3

// Generics imkon medihad ki yak classro baroi chand namudi malumot istifoda barand.


// Task4
//  enum Days
// {
//    Monday,
//     Tuesday,
//     Wednesday
// }
//  Task5

// Stack<int> intStack = new Stack<int>();

// intStack.Push(5);
// intStack.Push(10);
// intStack.Push(15);

// Console.WriteLine("Peek: " + intStack.Peek());

// Console.WriteLine("Pop: " + intStack.Pop());
// Console.WriteLine("Pop: " + intStack.Pop());
// Console.WriteLine("Pop: " + intStack.Pop());
// Console.WriteLine("Pop again: " + intStack.Pop());

// Console.WriteLine(" STRING STACK "); Stack<string> stringStack = new Stack<string>();

// stringStack.Push("A");
// stringStack.Push("B");
// stringStack.Push("C");
// Console.WriteLine("Peek: " + stringStack.Peek());
// Console.WriteLine("Pop: " + stringStack.Pop());
// //  Task6
// Library library = new Library();
// int choice;
// while (true)
// {
//     Console.WriteLine("\n1.Add 2.Show 3.Update 4.Delete 5.SearchTitle 6.SearchAuthor 0.Exit");
//     Console.Write("Choice: ");

//     try
//     {
//         choice = Convert.ToInt32(Console.ReadLine());

//         if (choice == 0)
//             break;

//         if (choice == 1)
//         {
//             int id = Convert.ToInt32(Console.ReadLine());
//             string title = Console.ReadLine();
//             string author = Console.ReadLine();
//             library.AddBook(new Book { Id = id, Title = title, Author = author });
//         }
//         else if (choice == 2)
//         library.DisplayBooks();
//         else if (choice == 3)
//         {
//             int id = Convert.ToInt32(Console.ReadLine());
//             string title = Console.ReadLine();
//             string author = Console.ReadLine();
//             library.UpdateBook(id, title, author);
//         }
//         else if (choice == 4)
//         {
//             int id = Convert.ToInt32(Console.ReadLine());
//             library.DeleteBook(id);
//         }
//         else if (choice == 5)
//         {
//             string title = Console.ReadLine();
//             Book b = library.SearchByTitle(title);
//             if (b != null)
//                 Console.WriteLine(b.Id + " " + b.Title + " " + b.Author);
//             else
//                 Console.WriteLine("Not found");
//         }
//         else if (choice == 6)
//         {
//             string author = Console.ReadLine();
//             var list = library.SearchByAuthor(author);
//             foreach (Book b in list)
//                 Console.WriteLine(b.Id + " " + b.Title + " " + b.Author);
//         }
//         else
//             Console.WriteLine("kori xato");
//     }
//     catch
//     {
//         Console.WriteLine("Error");
//     }
// }