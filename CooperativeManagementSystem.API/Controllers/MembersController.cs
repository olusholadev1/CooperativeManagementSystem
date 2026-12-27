
using System.Security.Claims;
using CooperativeManagementSystem.API.Authorization;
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
        private readonly IAuthorizationService _authorizationService;

        public MembersController(
            ApplicationDbContext context,
            IAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        // GET: api/Members
        // Admin sees all members; Member sees only their own record.
        [HttpGet]
        public async Task<IActionResult> GetAllMembers()
        {
            var isAdmin = User.IsInRole("Admin");

            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userId, out var authenticatedUserId))
            {
                return Unauthorized();
            }

            var query = _context.Members.AsQueryable();

            if (!isAdmin)
            {
                var memberId = await _context.Users
                    .Where(u => u.Id == authenticatedUserId)
                    .Select(u => u.MemberId)
                    .FirstOrDefaultAsync();

                if (!memberId.HasValue)
                {
                    return Forbid();
                }

                query = query.Where(m => m.Id == memberId.Value);
            }

            var members = await query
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
        // Only Admin can create members.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateMember(
            CreateMemberDto memberDto)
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
        // Member can access own record; Admin can access any record.
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMemberById(int id)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Member Not Found",
                    Detail = $"No member was found with ID {id}."
                });
            }

            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    member,
                    new SameMemberRequirement());

            if (!authorizationResult.Succeeded)
            {
                return Forbid();
            }

            var response = new MemberResponseDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                DateJoined = member.DateJoined
            };

            return Ok(response);
        }

        // PUT: api/Members/1
        // Member can update own record; Admin can update any record.
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMember(
            int id,
            CreateMemberDto memberDto)
        {
            var existingMember = await _context.Members
                .FirstOrDefaultAsync(m => m.Id == id);

            if (existingMember == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Member Not Found",
                    Detail = $"No member was found with ID {id}."
                });
            }

            var authorizationResult =
                await _authorizationService.AuthorizeAsync(
                    User,
                    existingMember,
                    new SameMemberRequirement());

            if (!authorizationResult.Succeeded)
            {
                return Forbid();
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
        // Only Admin can delete members.
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Member Not Found",
                    Detail = $"No member was found with ID {id}."
                });
            }

            _context.Members.Remove(member);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // TEMPORARY EXCEPTION HANDLING TEST
        // GET: api/Members/test-exception
        [HttpGet("test-exception")]
        [Authorize(Roles = "Admin")]
        public IActionResult TestException()
        {
            throw new Exception("This is a test exception.");
        }
    }
}
