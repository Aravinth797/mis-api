using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MisDataApi.Data;
using MisDataApi.Models;

namespace MisDataApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MisDataController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MisDataController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/misdata
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MisData>>> GetMisData()
        {
            return await _context.MisData.ToListAsync();
        }

        // GET: api/misdata/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MisData>> GetMisDataById(int id)
        {
            var record = await _context.MisData.FindAsync(id);

            if (record == null)
            {
                return NotFound();
            }

            return record;
        }
    }
}
