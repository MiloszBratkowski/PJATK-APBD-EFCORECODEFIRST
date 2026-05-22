using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_EFCORECODEFIRST.DTOs;
using PJATK_APBD_EFCORECODEFIRST.Services;

namespace PJATK_APBD_EFCORECODEFIRST.Controllers;

[Route("api/pcs")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IPCService _pcService;

    public PCsController(IPCService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var pcs = await _pcService.GetAllPCsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetByIdWithComponents(int id)
    {
        var pcDto = await _pcService.GetPCWithComponentsAsync(id);
        if (pcDto == null) return NotFound();
        return Ok(pcDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PCCreateUpdateDto requestDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var createdPc = await _pcService.CreatePCAsync(requestDto);
        return CreatedAtAction(nameof(GetByIdWithComponents), new { id = createdPc.Id }, createdPc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PCCreateUpdateDto updateDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updated = await _pcService.UpdatePCAsync(id, updateDto);
        if (!updated) return NotFound();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeletePCAsync(id);
        if (!deleted) return NotFound();

        return NoContent();
    }
}