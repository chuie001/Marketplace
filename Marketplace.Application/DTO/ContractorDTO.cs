using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Application.DTO
{
    public class ContractorDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public decimal Rating { get; set; }
    }
}
