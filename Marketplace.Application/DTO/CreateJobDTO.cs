using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Application.DTO
{
    public class CreateJobDTO
    {
        public Guid CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; }
    }
}
