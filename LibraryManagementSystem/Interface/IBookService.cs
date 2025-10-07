using LibraryManagementSystem.Dtos;
using LibraryManagementSystem.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Interface
{
    public interface IBookService
    {
        Task<ApiResponse<IEnumerable<BookDto>>> GetAll();
        Task<ApiResponse<BookDto>> GetById(int id);
        Task<ApiResponse<BookDto>> Add(BookCreateDto book);
        Task<ApiResponse<string>> Update(int id, BookCreateDto book); // message only
        Task<ApiResponse<string>> Delete(int id); // message only
    }
}
