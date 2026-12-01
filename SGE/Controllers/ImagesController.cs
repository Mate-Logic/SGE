using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGE.Data;
using SGE.Data.Models.Images;

namespace SGE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly SGEDbContext _context;

        public ImagesController(SGEDbContext context)
        {
            _context = context;
        }

        // GET: api/Images/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetAbstractImage(int id)
        {
            // Solo el contenido y el tipo, sin seguimiento (la imagen no se modifica)
            var image = await _context.Images.AsNoTracking()
                .Where(i => i.Id == id)
                .Select(i => new { i.ImageContent, i.TypeFile })
                .SingleOrDefaultAsync();

            if (image == null)
            {
                return NotFound();
            }

            return File(image.ImageContent, image.TypeFile);
        }
    }
}
