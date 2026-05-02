// class Library : ILibrary
// {
//     private List<Book> books = new List<Book>();
//     public void AddBook(Book book) => books.Add(book);
//     public void DisplayBooks()
//     {
//         foreach (var b in books)
//          Console.WriteLine(b.Id + " " + b.Title + " " + b.Author);
//     }
//     public void UpdateBook(int id)
//     {
//         foreach (var b in books)
//         {
//             if (b.Id == id)
//             {
//                 b.Title = Console.ReadLine();
//                 b.Author = Console.ReadLine();
//                 return;
//             }
//         }
//     }
//     public void DeleteBook(int id)
//     {
//         books.RemoveAll(b => b.Id == id);
//     }
//     public Book SearchByTitle(string title)
//     {
//         foreach (var b in books)
//             if (b.Title == title)
//                 return b;
//     }
//     public List<Book> SearchByAuthor(string author)
//     {
//         return books.FindAll(b => b.Author == author);
//     }
// }