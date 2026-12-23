using JobMatch.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobMatch.Api.Controllers;

[ApiController]
[Route("api/job-listings")]
public class JobListingsController : ControllerBase
{
	private static readonly List<JobListing> _jobListings = new();
	private static int _nextId = 1;

	[HttpGet]
	public ActionResult<List<JobListing>> GetAll() => Ok(_jobListings);

	[HttpGet("{id:int}")]
	public ActionResult<JobListing> GetById(int id)
	{
		var jobListing = _jobListings.FirstOrDefault(j => j.Id == id);
		if (jobListing is null) return NotFound();

		return Ok(jobListing);
	}

	[HttpPost]
	public ActionResult<JobListing> Create(CreateJobListingRequest request)
	{
		var jobListing = new JobListing
		{
			Id = _nextId++,
			Title = request.Title,
			Company = request.Company,
			City = request.City,
			Salary = request.Salary,
			Requirements = request.Requirements,

		};
		_jobListings.Add(jobListing);

		return CreatedAtAction(nameof(GetById), new { id = jobListing.Id }, jobListing);
	}

	[HttpPut("{id:int}")]
	public IActionResult Update(int id, UpdateJobListingRequest request)
	{
		var jobListing = _jobListings.FirstOrDefault(j => j.Id == id);
		if (jobListing is null) return NotFound();

		jobListing.Title = request.Title;
		jobListing.Company = request.Company;
		jobListing.City = request.City;
		jobListing.Salary = request.Salary;
		jobListing.Requirements = request.Requirements;

		return NoContent();
	}

	[HttpDelete("{id:int}")]
	public IActionResult Delete(int id)
	{
		var jobListing = _jobListings.FirstOrDefault(j => j.Id == id);
		if (jobListing is null) return NotFound();

		_jobListings.Remove(jobListing);

		return NoContent();
	}
    [HttpGet("{id:int}/requirements")]
    public ActionResult<List<string>> GetRequirements(int id)
    {
        var jobListing = _jobListings.FirstOrDefault(j => j.Id == id);
        if (jobListing is null) return NotFound();

        return Ok(jobListing.Requirements);
    }



}