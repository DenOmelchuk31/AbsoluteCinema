using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class ShowtimeData
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int HallId { get; set; }
    public DateTime StartTime { get; set; }
    public int Price { get; set; }
}

public class ShowtimeService : IShowtimeRepository
{
    private static ShowtimeService _instance;

    public static ShowtimeService Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ShowtimeService();
            return _instance;
        }
    }

    private List<Showtime> _showtimes = new();
    private int _nextId = 1;
    private string _filePath = "showtimes.json";

    private ShowtimeService() { }

    public void Load(MovieService movieService, HallService hallService)
    {
        if (!File.Exists(_filePath)) return;

        using (StreamReader sr = new StreamReader(_filePath))
        {
            string json = sr.ReadToEnd();
            var data = JsonSerializer.Deserialize<List<ShowtimeData>>(json) ?? new();

            foreach (var d in data)
            {
                var movie = movieService.GetById(d.MovieId);
                var hall = hallService.GetById(d.HallId);
                if (movie == null || hall == null) continue;
                _showtimes.Add(new Showtime(d.Id, movie, hall, d.StartTime, d.Price));
            }
        }
        _nextId = _showtimes.Count > 0 ? _showtimes.Max(s => s.Id) + 1 : 1;
    }

    private void Save()
    {
        var data = _showtimes.Select(s => new ShowtimeData
        {
            Id = s.Id,
            MovieId = s.Movie.Id,
            HallId = s.Hall.Id,
            StartTime = s.StartTime,
            Price = s.Price
        }).ToList();

        var options = new JsonSerializerOptions { WriteIndented = true };
        using (StreamWriter sw = new StreamWriter(_filePath))
        {
            sw.Write(JsonSerializer.Serialize(data, options));
        }
    }

    public void Add(Movie movie, Hall hall, DateTime startTime, int price)
    {
        _showtimes.Add(new Showtime(_nextId++, movie, hall, startTime, price));
        Save();
        Console.WriteLine("Showtime added.");
    }

    public void Remove(int id)
    {
        var showtime = _showtimes.FirstOrDefault(s => s.Id == id);
        if (showtime == null) { Console.WriteLine("Showtime not found."); return; }
        _showtimes.Remove(showtime);

        for (int i = 0; i < _showtimes.Count; i++)
            _showtimes[i].Id = i + 1;
        _nextId = _showtimes.Count + 1;

        Save();
        Console.WriteLine("Showtime removed.");
    }

    public void ShowAll()
    {
        if (_showtimes.Count == 0) { Console.WriteLine("No showtimes."); return; }
        foreach (var s in _showtimes) Console.WriteLine(s);
    }

    public void ShowByMovie(int movieId)
    {
        var result = _showtimes.Where(s => s.Movie.Id == movieId);
        foreach (var s in result) Console.WriteLine(s);
    }

    public void ShowToday()
    {
        var result = _showtimes.Where(s => s.StartTime.Date == DateTime.Today);
        if (!result.Any()) { Console.WriteLine("No showtimes today."); return; }
        foreach (var s in result) Console.WriteLine(s);
    }

    public void ShowFreeSeats(int showtimeId, List<Ticket> tickets)
    {
        var showtime = GetById(showtimeId);
        if (showtime == null) { Console.WriteLine("Showtime not found."); return; }

        var taken = tickets
            .Where(t => t.Showtime.Id == showtimeId)
            .Select(t => t.SeatNumber)
            .ToList();

        int total = showtime.Hall.SeatsCount;
        int cols = total <= 20 ? 5 : total <= 50 ? 10 : 15;
        int screenWidth = cols * 4;

        Console.WriteLine();
        Console.WriteLine("  " + new string(' ', screenWidth / 2 - 5) + "[ SCREEN ]");
        Console.WriteLine("  " + new string('-', screenWidth));
        Console.WriteLine();

        for (int i = 1; i <= total; i++)
        {
            if (taken.Contains(i))
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($" [{i,2}]");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($" [{i,2}]");
                Console.ResetColor();
            }

            if (i % cols == 0) Console.WriteLine();
        }

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("  [##] Free  ");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  [##] Taken  ");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"  Price: {showtime.Price}");
        Console.ResetColor();
        Console.WriteLine();
    }

    public Showtime GetById(int id) => _showtimes.FirstOrDefault(s => s.Id == id);
    public List<Showtime> GetAll() => _showtimes;
}