using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Application.DTO
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = [];
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int TotalPages { get; set; }
    }
}
