using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkplaceTasks.Api.Data;
using WorkplaceTasks.Api.DTOs;
using WorkplaceTasks.Api.Models;

namespace WorkplaceTasks.Api.Controllers;

[ApiController]
[Route("tasks")]
[Authorize(Roles = "admin,manager,member")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;
    public TasksController(AppDbContext db) => _db = db;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private string Role => User.FindFirstValue(ClaimTypes.Role)!;

    // BONUS: paginação + filtro por status
    // GET /tasks?status=Pending&page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskResponseDto>>> Get(
        [FromQuery] TaskState? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

        var query = _db.Tasks.AsNoTracking().AsQueryable();

        if (status is not null)
            query = query.Where(t => t.Status == status);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TaskResponseDto(
                t.Id, t.Title, t.Description, t.Status, t.CreatedByUserId, t.CreatedAt, t.UpdatedAt))
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> Create([FromBody] CreateTaskDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var now = DateTime.UtcNow;

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim(),
            Status = dto.Status,
            CreatedByUserId = UserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        var res = new TaskResponseDto(task.Id, task.Title, task.Description, task.Status, task.CreatedByUserId, task.CreatedAt, task.UpdatedAt);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, res);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(Guid id)
    {
        var t = await _db.Tasks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (t is null) return NotFound();

        return Ok(new TaskResponseDto(t.Id, t.Title, t.Description, t.Status, t.CreatedByUserId, t.CreatedAt, t.UpdatedAt));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var task = await _db.Tasks.FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return NotFound();

        // RBAC:
        // admin: pode tudo
        // manager: pode atualizar qualquer
        // member: só pode atualizar as que criou
        if (Role == "member" && task.CreatedByUserId != UserId)
            return Forbid();

        // apply patch
        var changed = false;

        if (dto.Title is not null)
        {
            task.Title = dto.Title.Trim();
            changed = true;
        }
        if (dto.Description is not null)
        {
            task.Description = dto.Description.Trim();
            changed = true;
        }
        if (dto.Status is not null)
        {
            task.Status = dto.Status.Value;
            changed = true;
        }

        if (!changed) return BadRequest(new { message = "No fields to update." });

        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(x => x.Id == id);
        if (task is null) return NotFound();

        // RBAC:
        // admin: pode apagar qualquer
        // manager: só apaga as que criou
        // member: só apaga as que criou
        if (Role != "admin" && task.CreatedByUserId != UserId)
            return Forbid();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
