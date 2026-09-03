using Microsoft.AspNetCore.Mvc;
using WalletFlow.Application.DTOs;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Errors;

namespace WalletFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _service;

        public TransactionController(ITransactionService service)
        {
            _service = service;
        }

        [HttpGet("{userId:guid}")]
        public async Task<IActionResult> GetAll(Guid userId)
        {
            var result = await _service.GetAllAsync(userId);
            return result.IsSuccess
                ? Ok(result.Value)
                : MapError(result.Error!);
        }

        [HttpGet("details/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.IsSuccess
                ? Ok(result.Value)
                : MapError(result.Error!);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TransactionCreateDto dto)
        {
            var result = await _service.AddAsync(dto);
            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created)
                : MapError(result.Error!);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TransactionCreateDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return result.IsSuccess
                ? NoContent()
                : MapError(result.Error!);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        private IActionResult MapError(DomainError error)
        {
            if (error is DomainError.ValidationError)
                return BadRequest(new { error.Code, error.Message });

            if (error.Code == TrasactionErrors.NotExists.Code)
                return NotFound(new { error.Code, error.Message });

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { error.Code, error.Message });
        }
    }
}
