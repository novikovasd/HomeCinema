using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using HomeCinema.Models;

namespace HomeCinema.Services
{
    public class CsvService
    {
        private readonly IMovieService _movieService;

        public CsvService(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public List<Movie> ImportFromFile(string filePath)
        {
            var result = new List<Movie>();
            var genres = _movieService.GetAllGenres();
            var defaultGenre = genres.FirstOrDefault();

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(';');
                if (parts.Length < 4) continue;

                var genreName = parts[1].Trim();
                var genre = genres.FirstOrDefault(g =>
                    g.Name.Equals(genreName, StringComparison.OrdinalIgnoreCase)) ?? defaultGenre;

                int.TryParse(parts[2].Trim(), out int year);

                result.Add(new Movie
                {
                    Title = parts[0].Trim(),
                    GenreId = genre?.Id ?? 1,
                    Year = year > 0 ? year : DateTime.Now.Year,
                    Director = parts[3].Trim(),
                    Description = parts.Length > 4 ? parts[4].Trim() : null
                });
            }

            return result;
        }
    }
}
