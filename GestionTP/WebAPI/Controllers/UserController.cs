using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Services;

[Authorize]
[Route("api/[controller]/[action]")]
[ApiController]
public class UserController(IUserService _userService, WebAPIContext _context) : ControllerBase
{
   

    // GET: api/User
    [HttpGet]
    public async Task<ActionResult<List<GetUsersDto>>> GetUsers()
    {
        var users = await _userService.GetUsersAsync();

        return Ok(users);
    }

    // GET: api/User/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GetUserDto>> GetUser( int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    // PUT: api/User/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutUser(int id,UpdateUserDto dto)
    {
        var updated = await _userService.UpdateUserAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }



    // POST: api/User
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<User>> PostUser(CreateUserDto user)
    {
        var newUser = await _userService.CreateUserAsync(user);

        return Ok(newUser);
    }

    // DELETE: api/User/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser( int id)
    {
        var disabled = await _userService.DisableUserAsync(id);

        if (!disabled)
        {
            return NotFound();
        }

        return NoContent();
    }


}
