using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeCinema.Models;
using HomeCinema.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace HomeCinema.ViewModels
{
    public partial class EditorViewModel : ObservableObject
    {
        private readonly IMovieService _movieService;
        private readonly int? _editingId;

        public ObservableCollection<Genre> Genres { get; } = new();

        [ObservableProperty]
        private string _windowTitle = "Добавить фильм";

        [ObservableProperty]
        private string _title = string.Empty;

        [ObservableProperty]
        private int _year = DateTime.Now.Year;

        [ObservableProperty]
        private string _director = string.Empty;

        [ObservableProperty]
        private string? _description;

        [ObservableProperty]
        private bool _isWatchLater;

        [ObservableProperty]
        private Genre? _selectedGenre;

        public EditorViewModel(IMovieService movieService, Movie? movie = null)
        {
            _movieService = movieService;

            foreach (var genre in _movieService.GetAllGenres())
            {
                Genres.Add(genre);
            }

            if (movie is null)
            {
                SelectedGenre = Genres.FirstOrDefault();
                return;
            }

            _editingId = movie.Id;
            WindowTitle = "Редактировать фильм";
            Title = movie.Title;
            Year = movie.Year;
            Director = movie.Director;
            Description = movie.Description;
            IsWatchLater = movie.IsWatchLater;
            SelectedGenre = Genres.FirstOrDefault(g => g.Id == movie.GenreId) ?? Genres.FirstOrDefault();
        }

        [RelayCommand]
        private void Save(Window window)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                MessageBox.Show("Введите название фильма.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedGenre is null)
            {
                MessageBox.Show("Выберите жанр.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var movie = new Movie
            {
                Id = _editingId ?? 0,
                Title = Title.Trim(),
                Year = Year,
                Director = Director.Trim(),
                Description = Description?.Trim(),
                IsWatchLater = IsWatchLater,
                GenreId = SelectedGenre.Id
            };

            if (_editingId is null)
            {
                _movieService.AddMovie(movie);
            }
            else
            {
                _movieService.UpdateMovie(movie);
            }

            window.DialogResult = true;
            window.Close();
        }

        [RelayCommand]
        private void Cancel(Window window)
        {
            window.DialogResult = false;
            window.Close();
        }
    }
}
