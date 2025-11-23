using Microsoft.AspNetCore.Mvc;
using WalletFlow.Application.Interfaces;
using WalletFlow.Application.Services.Transactions.DTO;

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
            => Ok(await _service.GetAllAsync(userId));

        [HttpGet("details/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var transaction = await _service.GetByIdAsync(id);
            return transaction == null ? NotFound() : Ok(transaction);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TransactionCreateDto dto)
        {
            await _service.AddAsync(dto);
            return Created();
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TransactionCreateDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok("Transação atualizada com sucesso.");
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return Ok("Transação excluída com sucesso.");
        }
    }
}
