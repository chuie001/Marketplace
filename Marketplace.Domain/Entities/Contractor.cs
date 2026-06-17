using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Domain.Entities
{
    public class Contractor
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public decimal Rating { get; set; }

        public List<JobOffer> JobOffers { get; set; } = new();
    }
}
