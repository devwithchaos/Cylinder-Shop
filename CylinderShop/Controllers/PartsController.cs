using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CylinderShop.Models;
using CylinderShop.Data;

[Route("api/[controller]")]
[ApiController]
public class PartsController : ControllerBase
{
    private readonly CylinderShopContext _context;
    public PartsController(CylinderShopContext context)
    {
        _context = context;
    }

    // GET: api/Parts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Part>>> GetPart()
    {
        return await _context.Parts.ToListAsync();
    }

    // GET: api/Parts/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Part>> GetPart(int id)
    {
        var part = await _context.Parts.FindAsync(id);

        if (part == null)
        {
            return NotFound();
        }

        return part;
    }

    // PUT: api/Parts/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPart(int? id, Part part)
    {
        if (id != part.ID)
        {
            return BadRequest();
        }

        _context.Entry(part).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PartExists(id))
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

    // POST: api/Parts
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Part>> PostPart(Part part)
    {
        _context.Parts.Add(part);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPart", new { id = part.ID }, part);
    }

    // DELETE: api/Part/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePart(int? id)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part == null)
        {
            return NotFound();
        }

        _context.Parts.Remove(part);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PartExists(int? id)
    {
        return _context.Parts.Any(e => e.ID == id);
    }
}
