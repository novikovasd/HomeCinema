using System;
using System.Collections.Generic;
using System.Text;

namespace HomeCinema.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; } = DateTime.Now.Year;
        public string Director { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsWatchLater { get; set; }

        public int GenreId { get; set; }
        public Genre? Genre { get; set; }

        public ICollection<WatchRecord> WatchRecords { get; set; } = new List<WatchRecord>();

        public bool IsWatched => WatchRecords.Count > 0;

        public string StatusText
        {
            get
            {
                if (IsWatched) return "Просмотрен";
                if (IsWatchLater) return "Посмотреть позже";
                return "Не просмотрен";
            }
        }

        public double AverageRating => WatchRecords.Count > 0
            ? Math.Round(WatchRecords.Average(r => r.Rating), 1)
            : 0.0;
    }
}
