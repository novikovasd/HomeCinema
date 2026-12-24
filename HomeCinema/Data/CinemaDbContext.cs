using HomeCinema.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeCinema.Data
{
    public class CinemaDbContext : DbContext
    {
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<WatchRecord> WatchRecords => Set<WatchRecord>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=home_cinema.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Фантастика" },
                new Genre { Id = 2, Name = "Драма" },
                new Genre { Id = 3, Name = "Комедия" },
                new Genre { Id = 4, Name = "Боевик" },
                new Genre { Id = 5, Name = "Триллер" },
                new Genre { Id = 6, Name = "Мультфильм" }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Интерстеллар",
                    GenreId = 1,
                    Year = 2014,
                    Director = "Кристофер Нолан",
                    Description = "Экспедиция через червоточину в поисках нового дома для человечества.",
                    IsWatchLater = false
                },
                new Movie
                {
                    Id = 2,
                    Title = "Начало",
                    GenreId = 1,
                    Year = 2010,
                    Director = "Кристофер Нолан",
                    Description = "Команда проникает в сны, чтобы внедрить идею в подсознание.",
                    IsWatchLater = true
                },
                new Movie
                {
                    Id = 3,
                    Title = "Побег из Шоушенка",
                    GenreId = 2,
                    Year = 1994,
                    Director = "Фрэнк Дарабонт",
                    Description = "История надежды и дружбы за стенами тюрьмы.",
                    IsWatchLater = false
                },
                new Movie
                {
                    Id = 4,
                    Title = "Зелёная миля",
                    GenreId = 2,
                    Year = 1999,
                    Director = "Фрэнк Дарабонт",
                    Description = "Необычный заключённый в блоке смертников меняет жизни надзирателей.",
                    IsWatchLater = true
                },
                new Movie
                {
                    Id = 5,
                    Title = "1+1",
                    GenreId = 3,
                    Year = 2011,
                    Director = "Оливье Накаш, Эрик Толедано",
                    Description = "Неожиданная дружба богатого аристократа и парня из пригорода.",
                    IsWatchLater = false
                },
                new Movie
                {
                    Id = 6,
                    Title = "Тёмный рыцарь",
                    GenreId = 4,
                    Year = 2008,
                    Director = "Кристофер Нолан",
                    Description = "Бэтмен противостоит хаосу, который приносит Джокер.",
                    IsWatchLater = false
                },
                new Movie
                {
                    Id = 7,
                    Title = "Остров проклятых",
                    GenreId = 5,
                    Year = 2010,
                    Director = "Мартин Скорсезе",
                    Description = "Два судебных пристава расследуют исчезновение пациентки клиники на острове.",
                    IsWatchLater = true
                },
                new Movie
                {
                    Id = 8,
                    Title = "Унесённые призраками",
                    GenreId = 6,
                    Year = 2001,
                    Director = "Хаяо Миядзаки",
                    Description = "Девочка Тихиро попадает в мир духов и пытается спасти родителей.",
                    IsWatchLater = false
                }
            );
        }
    }
}
