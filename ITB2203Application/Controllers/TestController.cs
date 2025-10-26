using ITB2203Application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITB2203Application.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    private readonly DataContext _context;

    public TestController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Test
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TestEntity>>> GetTestEntities()
    {
        return await _context.TestEntities.ToListAsync();
    }

    // GET: api/Test/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TestEntity>> GetTestEntity(int id)
    {
        var testEntity = await _context.TestEntities.FindAsync(id);

        if (testEntity == null)
        {
            return NotFound();
        }

        return testEntity;
    }

    // PUT: api/Test/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTestEntity(int id, TestEntity testEntity)
    {
        if (id != testEntity.Id)
        {
            return BadRequest();
        }

        _context.Entry(testEntity).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TestEntityExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Test
    [HttpPost]
    public async Task<ActionResult<TestEntity>> PostTestEntity(TestEntity testEntity)
    {
        _context.TestEntities.Add(testEntity);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetTestEntity", new { id = testEntity.Id }, testEntity);
    }

    // DELETE: api/Test/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTestEntity(int id)
    {
        var testEntity = await _context.TestEntities.FindAsync(id);
        if (testEntity == null)
        {
            return NotFound();
        }

        _context.TestEntities.Remove(testEntity);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TestEntityExists(int id)
    {
        return _context.TestEntities.Any(e => e.Id == id);
    }
}
