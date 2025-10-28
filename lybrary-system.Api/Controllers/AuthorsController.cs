using lybrary_system.Domain.Enums;
using lybrary_system.Application.Dto.Authors;
using lybrary_system.Application.Services.Implementation;
using lybrary_system.Application.Validation;
using Microsoft.AspNetCore.Mvc;

namespace lybrary_system.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController(AuthorService authorService, IValidator<CreateAuthorDto> createValidator) : ControllerBase
    {
        private readonly AuthorService _authorService = authorService;
        private readonly IValidator<CreateAuthorDto> _createValidator = createValidator;

        [HttpGet]
        public async Task<IActionResult> GetAuthors()
        {
            return Ok(await _authorService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(Guid id)
        {
            return Ok(await _authorService.GetByIdAsync(id));
        }

        [HttpGet("with-book-count")]
        public async Task<IActionResult> GetAuthorWithBookCount()
        {
            return Ok(await _authorService.GetAuthorsWithBookCountAsync());
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetFilteredAuthor([FromQuery]AuthorFilterType filter, [FromQuery]string serchTerm)
        {
            return Ok(await _authorService.GetFilterdByNameAsync(filter, serchTerm));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthor(CreateAuthorDto book)
        {
            var result = _createValidator.Validate(book);
            if(!result.IsValid)
                return BadRequest(result.Errors);

            var created = await _authorService.CreateAsync(book);
            return Ok(created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var result = await _authorService.DeleteAsync(id);
            if (!result)
                return BadRequest($"Ошибка при удалиении элемента с id:{id}");
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuthor(UpdateAuthorDto book)
        {
            var updated = await _authorService.UpdateAsync(book);
            return Ok(updated);
        }
    }
}
