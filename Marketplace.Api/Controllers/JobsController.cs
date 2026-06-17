using Marketplace.Domain.Entities;
using Marketplace.Application.DTO;
using Marketplace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobsController(AppDbContext context)
        {
            _context = context;
        }

        //Create Job - Only CUSTOMER can create
        [HttpPost]
        public async Task<IActionResult> Create(CreateJobDTO dto)
        {
            // Validate Budget
            if (dto.Budget <= 0)
                return BadRequest("Budget must be greater than 0");

            // Validate Description (mandatory)
            if (string.IsNullOrWhiteSpace(dto.Description))
                return BadRequest("Description is required");

            // Validate Start Date (should not be in the past)
            if (dto.StartDate < DateTime.UtcNow)
                return BadRequest("Start Date cannot be in the past");

            // Validate Due Date (must be after Start Date)
            if (dto.DueDate <= dto.StartDate)
                return BadRequest("Due Date must be after Start Date");

            // Validate Customer exists
            var customerExists = await _context.Customers
                .AnyAsync(x => x.Id == dto.CustomerId);

            if (!customerExists)
                return BadRequest("Customer does not exist");

            // Create job assigned to the customer
            var job = new Job
            {
                Id = Guid.NewGuid(),
                CustomerId = dto.CustomerId,  // Store which customer created it
                StartDate = dto.StartDate,
                DueDate = dto.DueDate,
                Budget = dto.Budget,
                Description = dto.Description
                // do not assign AcceptedByContractor here since  No contractor yet
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return Ok(new { jobId = job.Id, message = "Job created successfully" });
        }

        //Read All Jobs 

        [HttpGet]
        public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than 0");

            var result = await _context.Jobs
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new JobDTO
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Budget = x.Budget,
                    Description = x.Description,
                    StartDate = x.StartDate,
                    DueDate = x.DueDate,
                    Status = x.AcceptedBy != null ? "Accepted" : "Open"
                })
                .ToListAsync();

            return Ok(result); // Returns [] if no jobs
        }

        // Read Single Job by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var job = await _context.Jobs
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new JobDTO
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Budget = x.Budget,
                    Description = x.Description,
                    StartDate = x.StartDate,
                    DueDate = x.DueDate,
                    Status = x.AcceptedBy != null ? "Accepted" : "Open"
                })
                .FirstOrDefaultAsync();

            if (job == null)
                return NotFound("Job not found");

            return Ok(job);
        }

        // Read Jobs by Customer
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(Guid customerId, int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than 0");

            // Check if customer exists
            var customerExists = await _context.Customers
                .AnyAsync(x => x.Id == customerId);

            if (!customerExists)
                return NotFound("Customer not found");

            var jobs = await _context.Jobs
                .AsNoTracking()
                .Where(x => x.CustomerId == customerId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new JobDTO
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Budget = x.Budget,
                    Description = x.Description,
                    StartDate = x.StartDate,
                    DueDate = x.DueDate,
                    Status = x.AcceptedBy != null ? "Accepted" : "Open"
                })
                .ToListAsync();

            return Ok(jobs);  // Returns [] if customer has no jobs
        }

        // Read Available Jobs (for Contractors)
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable(int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest("Page and PageSize must be greater than 0");

            var jobs = await _context.Jobs
                .AsNoTracking()
                .Where(x => x.AcceptedBy == null)  // Only open jobs
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new JobDTO
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    Budget = x.Budget,
                    Description = x.Description,
                    StartDate = x.StartDate,
                    DueDate = x.DueDate,
                    Status = "Open"
                })
                .ToListAsync();

            return Ok(jobs);  // Returns [] if no available jobs
        }


        // Update Job
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, CreateJobDTO dto)
        {
            var job = await _context.Jobs
                .FirstOrDefaultAsync(x => x.Id == id);

            // Validate Job exists
            if (job == null)
                return NotFound("Job not found");

            // Validate Budget
            if (dto.Budget <= 0)
                return BadRequest("Budget must be greater than 0");

            // Validate Description (mandatory)
            if (string.IsNullOrWhiteSpace(dto.Description))
                return BadRequest("Description is required");

            // Validate Dates
            if (dto.DueDate <= dto.StartDate)
                return BadRequest("Due Date must be after Start Date");

            // Validate Start Date cannot be in the past
            if (dto.StartDate < DateTime.UtcNow && job.StartDate != dto.StartDate)
                return BadRequest("Start Date cannot be changed to the past");

            // Validate Customer exists
            var customerExists = await _context.Customers
                .AnyAsync(x => x.Id == dto.CustomerId);

            if (!customerExists)
                return BadRequest("Customer does not exist");

            // **IMPORTANT: Cannot update job with accepted offer**
            if (job.AcceptedBy != null)
                return BadRequest("Cannot update a job that has been accepted by a contractor");

            // **Cannot update job that has active offers**
            var hasActiveOffers = await _context.JobOffers
                .AnyAsync(x => x.JobId == id && !x.IsAccepted);

            job.CustomerId = dto.CustomerId;
            job.StartDate = dto.StartDate;
            job.DueDate = dto.DueDate;
            job.Budget = dto.Budget;
            job.Description = dto.Description;

            await _context.SaveChangesAsync();

            return Ok(job);
        }

        // Delete Job
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var job = await _context.Jobs
                .FirstOrDefaultAsync(x => x.Id == id);

            if (job == null)
                return NotFound("Job not found");

            // Cannot delete a job that already has an accepted offer
            var hasAcceptedOffer = await _context.JobOffers
                .AnyAsync(x => x.JobId == id && x.IsAccepted);

            if (hasAcceptedOffer)
                return BadRequest("Cannot delete a job with an accepted offer");

            _context.Jobs.Remove(job);

            await _context.SaveChangesAsync();

            return Ok(new { message = "Job deleted successfully" });
        }
    }
}