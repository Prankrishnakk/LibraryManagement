using LibraryManagementSystem.Data;
using LibraryManagementSystem.Dtos;
using LibraryManagementSystem.Interface;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Response;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<IEnumerable<BookDto>>> GetAll()
        {
            var books = await _context.Books
                .Select(b => new BookDto
                {
                    Title = b.Title,
                    Author = b.Author,
                    Year = b.Year
                })
                .ToListAsync();

            return new ApiResponse<IEnumerable<BookDto>>(books, "Books retrieved successfully");
        }

        public async Task<ApiResponse<BookDto>> GetById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return new ApiResponse<BookDto>("Book not found", false);

            var dto = new BookDto
            {
                Title = book.Title,
                Author = book.Author,
                Year = book.Year
            };

            return new ApiResponse<BookDto>(dto, "Book retrieved successfully");
        }

        public async Task<ApiResponse<BookDto>> Add(BookCreateDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Year = dto.Year
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var result = new BookDto
            {
                Title = book.Title,
                Author = book.Author,
                Year = book.Year
            };

            return new ApiResponse<BookDto>(result, "Book added successfully");
        }

        public async Task<ApiResponse<string>> Update(int id, BookCreateDto dto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return new ApiResponse<string>("Book not found", false);

           
            if (!string.IsNullOrWhiteSpace(dto.Title))
                book.Title = dto.Title;

            if (!string.IsNullOrWhiteSpace(dto.Author))
                book.Author = dto.Author;

            if (dto.Year > 0)  
                book.Year = dto.Year;

            await _context.SaveChangesAsync();

            return new ApiResponse<string>("Book updated successfully");
        }

        public async Task<ApiResponse<string>> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return new ApiResponse<string>("Book not found", false);

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return new ApiResponse<string>("Book deleted successfully");
        }
    }
}
