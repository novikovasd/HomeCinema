using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeCinema.Models;
using HomeCinema.Services;
using HomeCinema.Views;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;

namespace HomeCinema.ViewModels
{
    public partial class CatalogViewModel : ObservableObject
    {
        private readonly IMovieService _movieService;
        private readonly CsvService _csvService;

        public ObservableCollection<Movie> Movies { get; } = new();
        public ObservableCollection<Movie> WatchLaterMovies { get; } = new();
        public ObservableCollection<Genre> Genres { get; } = new();

        [ObservableProperty]
        private Movie? _selectedMovie;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private Genre? _selectedGenreFilter;

        public CatalogViewModel()
        {
            _movieService = new MovieService();
            _csvService = new CsvService(_movieService);
            LoadData();
        }

        partial void OnSearchTextChanged(string value) => RefreshLists();
        partial void OnSelectedGenreFilterChanged(Genre? value) => RefreshLists();

        [RelayCommand]
        private void LoadData()
        {
            Genres.Clear();
            Genres.Add(new Genre { Id = 0, Name = "Все жанры" });
            foreach (var genre in _movieService.GetAllGenres())
            {
                Genres.Add(genre);
            }

            SelectedGenreFilter = Genres.FirstOrDefault();
            RefreshLists();
        }

        private void RefreshLists()
        {
            var all = _movieService.GetAllMovies().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var q = SearchText.Trim();
                all = all.Where(m =>
                    m.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    m.Director.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedGenreFilter is { Id: > 0 })
            {
                all = all.Where(m => m.GenreId == SelectedGenreFilter.Id);
            }

            var filtered = all.ToList();

            Movies.Clear();
            WatchLaterMovies.Clear();

            foreach (var movie in filtered)
            {
                Movies.Add(movie);
                if (movie.IsWatchLater && !movie.IsWatched)
                {
                    WatchLaterMovies.Add(movie);
                }
            }
        }

        [RelayCommand]
        private void AddMovie()
        {
            var vm = new EditorViewModel(_movieService);
            var window = new EditorView { DataContext = vm, Owner = Application.Current.MainWindow };
            if (window.ShowDialog() == true)
            {
                RefreshLists();
            }
        }

        [RelayCommand]
        private void EditMovie()
        {
            if (SelectedMovie is null) return;

            var vm = new EditorViewModel(_movieService, SelectedMovie);
            var window = new EditorView { DataContext = vm, Owner = Application.Current.MainWindow };
            if (window.ShowDialog() == true)
            {
                RefreshLists();
            }
        }

        [RelayCommand]
        private void DeleteMovie()
        {
            if (SelectedMovie is null) return;

            var result = MessageBox.Show(
                $"Удалить фильм «{SelectedMovie.Title}»?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _movieService.DeleteMovie(SelectedMovie.Id);
                RefreshLists();
            }
        }

        [RelayCommand]
        private void MarkWatched()
        {
            if (SelectedMovie is null) return;

            var vm = new WatchViewModel(_movieService, SelectedMovie);
            var window = new WatchView { DataContext = vm, Owner = Application.Current.MainWindow };
            if (window.ShowDialog() == true)
            {
                RefreshLists();
            }
        }

        [RelayCommand]
        private void ImportCsv()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                Title = "Импорт фильмов из CSV"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                var imported = _csvService.ImportFromFile(dialog.FileName);
                foreach (var movie in imported)
                {
                    _movieService.AddMovie(movie);
                }

                RefreshLists();
                MessageBox.Show($"Импортировано фильмов: {imported.Count}", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
