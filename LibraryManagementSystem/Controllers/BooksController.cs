using LibraryManagementSystem.Dtos;
using LibraryManagementSystem.Interface;
using LibraryManagementSystem.Response;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;

namespace LibraryManagementSystem.Controllers
{
    [RoutePrefix("api/books")]
    public class BooksController : ApiController
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        // GET: api/books
        [HttpGet, Route("")]
        public async Task<IHttpActionResult> GetAllBooks()
        {
            var response = await _service.GetAll();
            return Ok(response);
        }

        // GET: api/books/{id}
        [HttpGet, Route("{id}")]
        public async Task<IHttpActionResult> GetBooks(int id)
        {
            var response = await _service.GetById(id);
            return Ok(response);
        }

   
        [HttpPost, Route("")]
        public async Task<IHttpActionResult> CreateBooks([FromBody] BookCreateDto book)
        {
            if (!ModelState.IsValid)
                return Ok(new ApiResponse<string>("Invalid data", false));

            var response = await _service.Add(book);
            return Ok(response);
        }

       
        [HttpPut, Route("{id}")]
        public async Task<IHttpActionResult> UpdateBooks(int id, [FromBody] BookCreateDto book)
        {
            if (!ModelState.IsValid)
                return Ok(new ApiResponse<string>("Invalid data", false));

            var response = await _service.Update(id, book);
            return Ok(response);
        }

        
        [HttpDelete, Route("{id}")]
        public async Task<IHttpActionResult> DeleteBooks(int id)
        {
            var response = await _service.Delete(id);
            return Ok(response); 
        }
    }
}
