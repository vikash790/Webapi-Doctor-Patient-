using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Webapi1.Data;
using Webapi1.Dto;
using Webapi1.Models;

namespace Webapi1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public DoctorsController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpPost]

        public async Task<IActionResult> Create([FromBody] DoctorDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Not found");
            }
            var doctor = _mapper.Map<Doctor>(dto);
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
            return Ok(doctor);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll()
        {
            var list = await _context.Doctors.ToListAsync();
            var find = _mapper.Map<List<DoctorDto>>(list);
            return Ok(find);
        }
        [HttpGet("Get by Id")]
        public async Task<ActionResult> GetbyId(int id)
        {
            var find= await _context.Doctors.FindAsync(id);
            var result = _mapper.Map<DoctorDto>(find);
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] DoctorDto dto)
        {

            var doctor = await _context.Doctors.FindAsync(id);
            if(doctor == null)
            {
                return NotFound();
            }
            _mapper.Map(dto,doctor);
            await _context.SaveChangesAsync();
            return Ok();


        }
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var find = await _context.Doctors.FindAsync(id);
            _context.Doctors.Remove(find);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
