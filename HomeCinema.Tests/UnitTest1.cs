using System;
using HomeCinema.Models;
using Xunit;

namespace HomeCinema.Tests;

public class MovieTests
{
    [Fact]
    public void StatusText_WhenNoWatchRecordsAndNotWatchLater_ReturnsNotWatched()
    {
        var movie = new Movie { Title = "Тест", IsWatchLater = false };

        Assert.False(movie.IsWatched);
        Assert.Equal("Не просмотрен", movie.StatusText);
    }

    [Fact]
    public void StatusText_WhenWatchLater_ReturnsWatchLater()
    {
        var movie = new Movie { Title = "Тест", IsWatchLater = true };

        Assert.False(movie.IsWatched);
        Assert.Equal("Посмотреть позже", movie.StatusText);
    }

    [Fact]
    public void StatusText_WhenHasWatchRecord_ReturnsWatched()
    {
        var movie = new Movie { Title = "Тест" };
        movie.WatchRecords.Add(new WatchRecord
        {
            WatchDate = DateTime.Today,
            Rating = 9
        });

        Assert.True(movie.IsWatched);
        Assert.Equal("Просмотрен", movie.StatusText);
    }

    [Fact]
    public void AverageRating_WhenMultipleRecords_ReturnsRoundedAverage()
    {
        var movie = new Movie { Title = "Тест" };
        movie.WatchRecords.Add(new WatchRecord { Rating = 8 });
        movie.WatchRecords.Add(new WatchRecord { Rating = 9 });
        movie.WatchRecords.Add(new WatchRecord { Rating = 7 });

        Assert.Equal(8.0, movie.AverageRating);
    }

    [Fact]
    public void AverageRating_WhenNoRecords_ReturnsZero()
    {
        var movie = new Movie { Title = "Тест" };

        Assert.Equal(0.0, movie.AverageRating);
    }
}