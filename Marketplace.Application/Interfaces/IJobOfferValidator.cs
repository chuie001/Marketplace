using Marketplace.Application.DTO;

namespace Marketplace.Application.Interfaces
{
    public interface IJobOfferValidator
    {
        Task<ValidationResult> ValidateAsync(
            CreateJobOfferDTO dto,
            Guid? existingOfferId = null);
    }
}