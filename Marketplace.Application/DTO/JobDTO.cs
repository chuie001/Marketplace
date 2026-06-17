using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Application.DTO
{
    public class JobDTO
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public Guid? AcceptedBy { get; set; }
        public string Status { get; set; }  // "Open" or "Accepted"
    }
}
