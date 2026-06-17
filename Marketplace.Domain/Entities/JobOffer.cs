using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Domain.Entities
{
    public class JobOffer
    {
        public Guid Id { get; set; }

        public Guid JobId { get; set; }

        public Guid ContractorId { get; set; }

        public decimal Price { get; set; }

        public bool IsAccepted { get; set; } = false;

        public Job Job { get; set; }

        public Contractor Contractor { get; set; }
    }
}
