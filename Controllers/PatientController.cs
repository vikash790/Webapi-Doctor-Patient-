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
    public class PatientController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public PatientController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PatientDto dto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest("Not valid");
            }
            var result= _mapper.Map<Patient>(dto);
            await _context.Patients.AddAsync(result);
            await _context.SaveChangesAsync();
            return Ok(result);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDetailDto>>> GetAll()
        {
            var list=await _context.Patients.Include(x => x.Doctor).ToListAsync();
            var result=_mapper.Map<List<PatientDetailDto>>(list);
            return Ok(result);
        }
        [HttpGet("get by id")]
        public async Task<ActionResult> Getbyid(int id)
        {
            var find=await _context.Patients.Include(p=>p.Doctor).FirstOrDefaultAsync(p=>p.Id==id);
            var result= _mapper.Map<PatientDetailDto>(find);
            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] PatientDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null)
                return NotFound($"Patient with ID {id} not found");

            _mapper.Map(dto, patient);
            await _context.SaveChangesAsync();

            return Ok("Patient updated successfully");
        }
        [HttpPut("Updatefew")]
        public async Task<ActionResult> DetailUpdate(int id, [FromBody] PatientUpdateDto dto)
        {
            var find= await _context.Patients.FirstOrDefaultAsync(p=>p.Id==id);
           _mapper.Map(dto,find);
            await _context.SaveChangesAsync();
            return Ok("Updated syccessfully");
        }
        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var find=await _context.Patients.FirstOrDefaultAsync(p=>p.Id== id); 
             _context.Patients.Remove(find);
            await _context.SaveChangesAsync();
            return Ok("Succesfully deleted");
        }

    }
}
