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
            var abstractImage = await _context.Images.FindAsync(id);

            if (abstractImage == null)
            {
                return NotFound();
            }

            return File(abstractImage.ImageContent, abstractImage.TypeFile);
        }
    }
}
