using Marketplace.Application.DTO;
using Marketplace.Application.Interfaces;
using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Application.Validators
{
    public class JobOfferValidator : IJobOfferValidator
    {
        private readonly AppDbContext _context;

        public JobOfferValidator(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ValidationResult> ValidateAsync(
            CreateJobOfferDTO dto,
            Guid? existingOfferId = null)
        {
            var result = new ValidationResult();

            if (dto.Price <= 0)
                result.Errors.Add("Price must be greater than 0");

            var job = await _context.Jobs
                .FirstOrDefaultAsync(x => x.Id == dto.JobId);

            if (job == null)
            {
                result.Errors.Add("Job does not exist");
                return result;
            }

            if (job.AcceptedBy != null)
                result.Errors.Add("Job already has an accepted offer");

            if (job.StartDate <= DateTime.UtcNow)
                result.Errors.Add("Job already started");

            var contractorExists = await _context.Contractors
                .AnyAsync(x => x.Id == dto.ContractorId);

            if (!contractorExists)
                result.Errors.Add("Contractor does not exist");

            var duplicateOffer = await _context.JobOffers
                .AnyAsync(x =>
                    x.JobId == dto.JobId &&
                    x.ContractorId == dto.ContractorId &&
                    (existingOfferId == null || x.Id != existingOfferId));

            if (duplicateOffer)
                result.Errors.Add("Contractor already submitted an offer");

            return result;
        }
    }
}