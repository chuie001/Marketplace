using Marketplace.Application.DTO;
using Marketplace.Application.Interfaces;
using Marketplace.Domain.Entities;
using Marketplace.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobOffersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJobOfferValidator _validator;

        public JobOffersController(
            AppDbContext context,
            IJobOfferValidator validator)
        {
            _context = context;
            _validator = validator;
        }


        // Create a new job offer
        [HttpPost]
        public async Task<IActionResult> Create(CreateJobOfferDTO dto)
        {
            var validation = await _validator.ValidateAsync(dto);

            if (!validation.IsValid)
                return BadRequest(validation.Errors);

            var offer = new JobOffer
            {
                Id = Guid.NewGuid(),
                JobId = dto.JobId,
                ContractorId = dto.ContractorId,
                Price = dto.Price,
                IsAccepted = false
            };

            _context.JobOffers.Add(offer);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                offerId = offer.Id,
                message = "Offer created successfully"
            });
        }

        // Get all offers for a specific job
        [HttpGet("job/{jobId}")]
        public async Task<IActionResult> GetByJob(Guid jobId)
        {
            // Check if job exists
            var jobExists = await _context.Jobs
                .AnyAsync(x => x.Id == jobId);

            if (!jobExists)
                return NotFound("Job not found");

            var result = await _context.JobOffers
                .AsNoTracking()
                .Where(x => x.JobId == jobId)
                .Select(x => new JobOfferDTO
                {
                    Id = x.Id,
                    JobId = x.JobId,
                    ContractorId = x.ContractorId,
                    Price = x.Price,
                    IsAccepted = x.IsAccepted
                })
                .ToListAsync();

            if (result.Count == 0)
                return Ok(new { message = "This job has no offers", offers = result });

            return Ok(result);  // Returns list of offers when present
        }

        // Get all offers by contractor
        [HttpGet("contractor/{contractorId}")]
        public async Task<IActionResult> GetByContractor(Guid contractorId)
        {
            // Check if contractor exists
            var contractorExists = await _context.Contractors
                .AnyAsync(x => x.Id == contractorId);

            if (!contractorExists)
                return NotFound("Contractor not found");

            var result = await _context.JobOffers
                .AsNoTracking()
                .Where(x => x.ContractorId == contractorId)
                .Select(x => new JobOfferDTO
                {
                    Id = x.Id,
                    JobId = x.JobId,
                    ContractorId = x.ContractorId,
                    Price = x.Price,
                    IsAccepted = x.IsAccepted
                })
                .ToListAsync();

            if (result.Count == 0)
                return Ok(new { message = "This contractor has no job offers", offers = result });

            return Ok(result);  // Returns list of offers when present
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, CreateJobOfferDTO dto)
        {
            var offer = await _context.JobOffers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (offer == null)
                return NotFound("Job offer not found");

            // Cannot update accepted offers
            if (offer.IsAccepted)
                return BadRequest("Accepted offers cannot be modified");

            var validation = await _validator.ValidateAsync(dto, id);

            if (!validation.IsValid)
                return BadRequest(validation.Errors);

            offer.JobId = dto.JobId;
            offer.ContractorId = dto.ContractorId;
            offer.Price = dto.Price;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Offer updated successfully" });
        }

        // Delete a job offer
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var offer = await _context.JobOffers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (offer == null)
                return NotFound("Job offer not found");

            // Cannot delete accepted offers
            if (offer.IsAccepted)
                return BadRequest("Accepted offers cannot be deleted");

            _context.JobOffers.Remove(offer);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Offer deleted successfully" });
        }

        // Accept a job offer (Customer accepts contractor's offer)
        [HttpPost("{id}/accept")]
        public async Task<IActionResult> Accept(Guid id, Guid customerId)
        {
            var offer = await _context.JobOffers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (offer == null)
                return NotFound("Offer not found");


            var job = await _context.Jobs
                .FirstOrDefaultAsync(x => x.Id == offer.JobId);

            if (job == null)
                return NotFound("Job not found");

            // Verify customer owns the job (authorization)
            if (job.CustomerId != customerId)
                return StatusCode(403, "Only the job creator can accept offers");

            // Cannot accept if job is already accepted
            if (job.AcceptedByContractorId != null)
                return BadRequest("Job already has an accepted offer");

            // Accept this offer
            offer.IsAccepted = true;
            job.AcceptedByContractorId = offer.ContractorId;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Offer accepted successfully" });
        }

        // Reject a job offer
        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(Guid id)
        {
            var offer = await _context.JobOffers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (offer == null)
                return NotFound("Offer not found");

            if (offer.IsAccepted)
                return BadRequest("Accepted offers cannot be rejected");

            _context.JobOffers.Remove(offer);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Offer rejected successfully" });
        }

    }
}