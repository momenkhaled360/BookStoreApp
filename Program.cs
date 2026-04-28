using BookStoreApp.Data;

class Program
{
    static void Main(string[] args)
    {
        var context = new BookStoreContext();
        //context.Database.EnsureCreated();
        //Console.WriteLine("Database Created Successfully");
    }
}