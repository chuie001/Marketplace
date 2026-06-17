using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Domain.Entities
{
    public class Job
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public decimal Budget { get; set; }

        public string Description { get; set; }

        public Customer Customer { get; set; }

        public Contractor? AcceptedBy { get; set; } // nullable navigation

        public Guid? AcceptedByContractorId { get; set; } // keep this nullable FK property

        public List<JobOffer> JobOffers { get; set; } = new();
    }
}
