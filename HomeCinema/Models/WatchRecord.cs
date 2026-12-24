using System;
using System.Collections.Generic;
using System.Text;

namespace HomeCinema.Models
{
    public class WatchRecord
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        public DateTime WatchDate { get; set; } = DateTime.Today;
        public int Rating { get; set; } = 8;
        public string? Comment { get; set; }
    }
}
