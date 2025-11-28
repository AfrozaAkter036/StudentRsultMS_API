using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AFP.Models;

namespace AFP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Students
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var data=await _context.Students
                .Include(s=>s.Results)
                .ToListAsync();
            return Ok(data);
        }

        // GET: api/Students/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudents(int id)
        {
            var data = await _context.Students
                .Include(s => s.Results)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (data == null)
            {
                return NotFound($"No student found with ID : {id}");
            }

            return Ok(data);
        }

        // PUT: api/Students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudents(int id, Students data)
        {
           var existing= await _context.Students
                .Include(s=>s.Results)
                .FirstOrDefaultAsync(s=>s.Id==id);
            if (existing == null)
            {
                return NotFound($"No student found with ID : {id}");
            }
            existing.Name = data.Name;
            existing.Age = data.Age;
            existing.IsCurrentStudent = data.IsCurrentStudent;
            existing.DOB=data.DOB;
            var incomingIds= data.Results.Select(r=>r.Id).ToList();
            var ResultRemove= existing.Results.Where(r=> !incomingIds.Contains(r.Id)).ToList();
            _context.Results.RemoveRange(ResultRemove);
            foreach (var newResult in data.Results)
            {
                if (newResult.Id > 0)
                {
                    var old = existing.Results.FirstOrDefault(r => r.Id == newResult.Id);
                    if (old == null)
                    {
                        old.ExamName = newResult.ExamName;
                        old.ExamGrade = newResult.ExamGrade;
                    }
                }
                else
                { 
                    newResult.StudentId=existing.Id;
                    existing.Results.Add(newResult);
                }
            }
            await _context.SaveChangesAsync();

            return Ok(data);
        }

        // POST: api/Students
        [HttpPost]
        public async Task<IActionResult> PostStudents(Students data)
        {
            if ( data==null)
            {
                return BadRequest("Invalid Student data!");
                
            }
            foreach (var result in data.Results)
            {
                result.StudentId = data.Id; 
            }
            _context.Students.Add(data);
            await _context.SaveChangesAsync();

            return Ok(data);
        }

        // DELETE: api/Students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudents(int id)
        {
            var data = await _context.Students
                .Include(s=>s.Results)
                .FirstOrDefaultAsync(s=>s.Id==id);
            if (data == null)
            {
                return NotFound($"No student found with ID : {id}");
            }

            _context.Students.Remove(data);
            await _context.SaveChangesAsync();

            return Ok($"Successfully Deleted ID: {id}");
        }

        
    }
}
