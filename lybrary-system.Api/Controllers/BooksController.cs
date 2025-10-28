using lybrary_system.Domain.Enums;
using lybrary_system.Application.Dto.Books;
using lybrary_system.Application.Services.Implementation;
using lybrary_system.Application.Validation;
using Microsoft.AspNetCore.Mvc;


namespace lybrary_system.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController(BookService bookService, IValidator<CreateBookDto> validator) : ControllerBase
    {
        private readonly BookService _bookService = bookService;
        private readonly IValidator<CreateBookDto> _validator = validator;

        [HttpGet("")]
        public async Task<IActionResult> GetBooks()
        {
            return Ok(await _bookService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            return Ok(await _bookService.GetByIdAsync(id));
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetBookFilteredByYear([FromQuery]BookFilterType filter, [FromQuery]int year)
        {
            return Ok(await _bookService.GetFilteredByYear(filter, year));
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateBook(CreateBookDto book) 
        {
            var result = _validator.Validate(book);
            if(!result.IsValid)
                return BadRequest(result);
            var created = await _bookService.CreateAsync(book);
            return Ok(created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var result = await _bookService.DeleteAsync(id);
            if(!result)
                return BadRequest($"Ошибка при удалиении элемента с id:{id}");
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(UpdateBookDto book) 
        {
            var updated = await _bookService.UpdateAsync(book);
            return Ok(updated);
        }


    }
}
