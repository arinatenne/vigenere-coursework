using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VigenereServer.Models;
using VigenereServer.Services;

namespace VigenereServer.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CipherController : ControllerBase
{
    [HttpPost("encrypt")]
    public IActionResult Encrypt([FromBody] CipherRequest req)
    {
        try { return Ok(new CipherResponse(VigenereCipher.Encrypt(req.Text, req.Key))); }
        catch (Exception e) { return BadRequest(e.Message); }
    }

    [HttpPost("decrypt")]
    public IActionResult Decrypt([FromBody] CipherRequest req)
    {
        try { return Ok(new CipherResponse(VigenereCipher.Decrypt(req.Text, req.Key))); }
        catch (Exception e) { return BadRequest(e.Message); }
    }
}