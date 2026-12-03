using JobsApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    // CHECKPOINT 1: datos fijos escritos en el código. Todavía no hay base de datos.
    private static readonly List<Job> Jobs =
    [
        new Job
        {
            Id = 1,
            Title = "Senior React Developer",
            Type = "Full-time",
            Description = "Buscamos un desarrollador front-end con experiencia en React.",
            Location = "Boston, MA",
            Salary = "$70k - $80k",
            Company = new Company
            {
                Name = "NewTek",
                ContactEmail = "contact@teksolution.com",
                ContactPhone = "555-555-5555"
            }
        },
        new Job
        {
            Id = 2,
            Title = "Front-end Engineer (React & Redux)",
            Type = "Full-time",
            Description = "Únete a nuestro equipo en Miami, FL.",
            Location = "Miami, FL",
            Salary = "$70k - $80k",
            Company = new Company
            {
                Name = "Veneer Solutions",
                ContactEmail = "contact@loremipsum.com",
                ContactPhone = "555-555-5555"
            }
        },
        new Job
        {
            Id = 3,
            Title = "React.js Dev",
            Type = "Part-time",
            Description = "Proyectos interesantes en Brooklyn, NY.",
            Location = "Brooklyn, NY",
            Salary = "$60k - $70k",
            Company = new Company
            {
                Name = "Dolor Cloud",
                ContactEmail = "contact@dolorcloud.com",
                ContactPhone = "555-555-5555"
            }
        }
    ];
    private static int _nextId = 4;

    // GET: api/jobs
    [HttpGet]
    public IActionResult GetAll(
       [FromQuery(Name = "_page")] int page = 1,
       [FromQuery(Name = "__perPage")] int perPage = 10)
    {
            var pageJobs = Jobs.Skip((page - 1) * perPage).Take(perPage);
            return Ok(new{ data = pageJobs});
        }

    // GET: api/jobs/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var job = Jobs.Find(j => j.Id == id);
        return job is null ? NotFound() : Ok(job);
    }
    //POST: api/jobs
    [HttpPost]
    public IActionResult Create(Job job)
    {
        job.Id = _nextId++;
        Jobs.Add(job);
        return CreatedAtAction(nameof(GetById), new { id = job.Id }, job); //201
}

//PUT: api/jobs/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Job job)
    {
        var index = Jobs.FindIndex(j => j.Id == id);
        if (index == -1) return NotFound();

        job.Id = id; 
        Jobs[index] = job;
        return Ok(job);
    }

    //DELETE: api/jobs/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var removed = Jobs.RemoveAll(j => j.Id == id);
        return removed == 0 ? NotFound() : NoContent(); //204 o 404
    }
}