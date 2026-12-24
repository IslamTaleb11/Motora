using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Customers
{
    public class CustomerQuerySearchDTO
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string SearchTerm { get; set; }
        // Query string binding: /api/Customers?page=2&pageSize=50&filter=Active
        [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
        public int PageSize { get; set; } = 20;

        public Shared.Enums.CustomerFilterEnum.CustomerFilter Filter { get; set; } = Shared.Enums.CustomerFilterEnum.CustomerFilter.All;

        [System.ComponentModel.DataAnnotations.Required]
        public Shared.Enums.CustomerSortEnum.CustomerSort? Sort { get; set; }
    }
}
