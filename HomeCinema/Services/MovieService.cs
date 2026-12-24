using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using HomeCinema.Data;
using HomeCinema.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeCinema.Services
{
    public interface IMovieService
    {
        List<Movie> GetAllMovies();
        List<Genre> GetAllGenres();
        void AddMovie(Movie movie);
        void UpdateMovie(Movie movie);
        void DeleteMovie(int movieId);
        void AddWatchRecord(WatchRecord record);
    }

    public class MovieService : IMovieService
    {
        public MovieService()
        {
            using var db = new CinemaDbContext();
            db.Database.EnsureCreated();
        }

        public List<Movie> GetAllMovies()
        {
            using var db = new CinemaDbContext();
            return db.Movies
                .Include(m => m.Genre)
                .Include(m => m.WatchRecords)
                .OrderBy(m => m.Title)
                .ToList();
        }

        public List<Genre> GetAllGenres()
        {
            using var db = new CinemaDbContext();
            return db.Genres.OrderBy(g => g.Name).ToList();
        }

        public void AddMovie(Movie movie)
        {
            using var db = new CinemaDbContext();
            movie.Genre = null;
            db.Movies.Add(movie);
            db.SaveChanges();
        }

        public void UpdateMovie(Movie movie)
        {
            using var db = new CinemaDbContext();
            var existing = db.Movies.FirstOrDefault(m => m.Id == movie.Id);
            if (existing is null) return;

            existing.Title = movie.Title;
            existing.GenreId = movie.GenreId;
            existing.Year = movie.Year;
            existing.Director = movie.Director;
            existing.Description = movie.Description;
            existing.IsWatchLater = movie.IsWatchLater;

            db.SaveChanges();
        }

        public void DeleteMovie(int movieId)
        {
            using var db = new CinemaDbContext();
            var movie = db.Movies.FirstOrDefault(m => m.Id == movieId);
            if (movie is null) return;

            db.Movies.Remove(movie);
            db.SaveChanges();
        }

        public void AddWatchRecord(WatchRecord record)
        {
            using var db = new CinemaDbContext();
            db.WatchRecords.Add(record);
            db.SaveChanges();
        }
    }
}
