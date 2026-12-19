using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Clubs.DTOs
{
    public class ClubSearchDto : PaginationParams
    {
        public string? ClubName { get; set; }
        public string? ClubCity { get; set; }
        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }
    }
}
