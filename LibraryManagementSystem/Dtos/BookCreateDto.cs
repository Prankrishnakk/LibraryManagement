using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LibraryManagementSystem.Dtos
{
    
    public class BookCreateDto
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
    }

    
    public class BookDto
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
    }
}