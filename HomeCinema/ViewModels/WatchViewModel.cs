using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeCinema.Models;
using HomeCinema.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace HomeCinema.ViewModels
{
    public partial class WatchViewModel : ObservableObject
    {
        private readonly IMovieService _movieService;
        private readonly Movie _movie;

        public string MovieTitle => _movie.Title;

        [ObservableProperty]
        private DateTime _watchDate = DateTime.Today;

        [ObservableProperty]
        private int _rating = 8;

        [ObservableProperty]
        private string? _comment;

        public WatchViewModel(IMovieService movieService, Movie movie)
        {
            _movieService = movieService;
            _movie = movie;
        }

        [RelayCommand]
        private void Save(Window window)
        {
            var record = new WatchRecord
            {
                MovieId = _movie.Id,
                WatchDate = WatchDate,
                Rating = Math.Clamp(Rating, 1, 10),
                Comment = Comment?.Trim()
            };

            _movieService.AddWatchRecord(record);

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
