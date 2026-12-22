using ClientManagement.API.DTOs;
using ClientManagement.API.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Timeouts;

namespace ClientManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private const long MaxContractSize = 5 * 1024 * 1024;

    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ClientReadDto>>> GetClients([FromQuery] ClientQuery query, [FromServices] IValidator<ClientQuery> validator)
    {
        await validator.ValidateAndThrowAsync(query);

        return Ok(await _clientService.GetClientsAsync(query));
    }

    [HttpGet("slow")]
    [RequestTimeout(2000)]
    public async Task<IActionResult> Slow(CancellationToken ct)
    {
        await Task.Delay(5000, ct);
        return Ok();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientReadDto>> GetById(int id)
    {
        return Ok(await _clientService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<ClientReadDto>> Create(ClientCreateDto dto, [FromServices] IValidator<ClientCreateDto> validator)
    {
        await validator.ValidateAndThrowAsync(dto);

        var client = await _clientService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
    }

    [HttpPost("{id:int}/contract")]
    public async Task<IActionResult> UploadContract(int id, IFormFile file)
    {
        if (file.Length == 0)
            return BadRequest("Файл порожній");

        if (file.Length > MaxContractSize)
            return BadRequest("Файл більший за 5 МБ");

        if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Дозволено лише .pdf");

        if (!IsPdf(file))
            return BadRequest("Файл не є справжнім PDF");

        return await _clientService.UploadContractAsync(id, file) ? NoContent() : NotFound();
    }

    [HttpGet("{id:int}/contract")]
    public async Task<IActionResult> DownloadContract(int id)
    {
        var contract = await _clientService.GetContractAsync(id);

        if (contract is null)
            return NotFound();

        return PhysicalFile(contract.Value.Path, "application/pdf", contract.Value.OriginalName);
    }

    [HttpDelete("{id:int}/contract")]
    public async Task<IActionResult> DeleteContract(int id)
    {
        return await _clientService.DeleteContractAsync(id) ? NoContent() : NotFound();
    }

    private static bool IsPdf(IFormFile file)
    {
        var header = new byte[4];
        using var stream = file.OpenReadStream();
        var read = stream.ReadAtLeast(header, 4, throwOnEndOfStream: false);
        return read == 4 && header.SequenceEqual("%PDF"u8.ToArray());
    }
}
