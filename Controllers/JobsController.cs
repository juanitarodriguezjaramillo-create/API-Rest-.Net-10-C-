using JobsApi.Models;
using JobsApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace JobsApi.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly JobRepository _repository;

    public JobsController(JobRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery(Name = "_page")] int page = 1,
        [FromQuery(Name = "_per_page")] int perPage = 10,
        [FromQuery(Name = "_limit")] int? limit = null)
    {
        if (page < 1) page = 1;
        if (limit is > 0) perPage = limit.Value;
        else if (perPage < 1) perPage = 10;

        var jobs = await _repository.GetAllAsync(page, perPage);
        return Ok(new { data = jobs });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var job = await _repository.GetByIdAsync(id);
        return job is null ? NotFound() : Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Job job)
    {
        var created = await _repository.CreateAsync(job);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Job job)
    {
        var updated = await _repository.UpdateAsync(id, job);
        return updated ? Ok(job) : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}