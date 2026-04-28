using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreApp.Models
{
    public class Author
    {

            public int Id { get; set; }
            public string FirstName { get; set; } = null!;
            public string LastName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string Biography { get; set; } = null!;
            public DateTime DateOfBirth { get; set; }

            public List<Book> Books { get; set; } = [];
    }
}
