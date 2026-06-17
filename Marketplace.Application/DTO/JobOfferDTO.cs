using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Application.DTO
{
    public class JobOfferDTO
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid ContractorId { get; set; }
        public decimal Price { get; set; }
        public bool IsAccepted { get; set; }
    }
}
