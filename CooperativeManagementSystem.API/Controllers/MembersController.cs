
using CooperativeManagementSystem.API.Data;
using CooperativeManagementSystem.API.DTOs;
using CooperativeManagementSystem.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CooperativeManagementSystem.API.Controllers
{
    [Authorize(Policy = "MemberAccess")]
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MembersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Members
        [HttpGet]
        public async Task<IActionResult> GetAllMembers()
        {
            var members = await _context.Members
                .Select(m => new MemberResponseDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    DateJoined = m.DateJoined
                })
                .ToListAsync();

            return Ok(members);
        }

        // POST: api/Members
        [HttpPost]
        public async Task<IActionResult> CreateMember(CreateMemberDto memberDto)
        {
            var member = new Member
            {
                FirstName = memberDto.FirstName,
                LastName = memberDto.LastName,
                Email = memberDto.Email,
                PhoneNumber = memberDto.PhoneNumber,
                DateJoined = DateTime.UtcNow
            };

            _context.Members.Add(member);

            await _context.SaveChangesAsync();

            var response = new MemberResponseDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                DateJoined = member.DateJoined
            };

            return CreatedAtAction(
                nameof(GetMemberById),
                new { id = member.Id },
                response);
        }

        // GET: api/Members/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            var member = await _context.Members
                .Where(m => m.Id == id)
                .Select(m => new MemberResponseDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    DateJoined = m.DateJoined
                })
                .FirstOrDefaultAsync();

            if (member == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Member Not Found",
                    Detail = $"No member was found with ID {id}."
                });
            }

            return Ok(member);
        }

        // PUT: api/Members/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(
            int id, CreateMemberDto memberDto)
        {
            var existingMember = await _context.Members.FindAsync(id);

            if (existingMember == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Member Not Found",
                    Detail = $"No member was found with ID {id}."
                });
            }

            existingMember.FirstName = memberDto.FirstName;
            existingMember.LastName = memberDto.LastName;
            existingMember.Email = memberDto.Email;
            existingMember.PhoneNumber = memberDto.PhoneNumber;

            await _context.SaveChangesAsync();

            var response = new MemberResponseDto
            {
                Id = existingMember.Id,
                FirstName = existingMember.FirstName,
                LastName = existingMember.LastName,
                Email = existingMember.Email,
                PhoneNumber = existingMember.PhoneNumber,
                DateJoined = existingMember.DateJoined
            };

            return Ok(response);
        }

        // DELETE: api/Members/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
            {
                throw new KeyNotFoundException(
                    $"No member was found with ID {id}.");
            }

            _context.Members.Remove(member);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // TEMPORARY EXCEPTION HANDLING TEST
        // GET: api/Members/test-exception
        [HttpGet("test-exception")]
        public IActionResult TestException()
        {
            throw new Exception("This is a test exception.");
        }
    }
}
