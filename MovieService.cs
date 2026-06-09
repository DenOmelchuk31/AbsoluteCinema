using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class MovieService : IMovieRepository
{
    private static MovieService _instance;

    public static MovieService Instance
    {
        get
        {
            if (_instance == null)
                _instance = new MovieService();
            return _instance;
        }
    }

    private List<Movie> _movies = new();
    private int _nextId = 1;
    private string _filePath = "movies.json";

    private MovieService()
    {
        Load();
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;

        using (StreamReader sr = new StreamReader(_filePath))
        {
            string json = sr.ReadToEnd();
            _movies = JsonSerializer.Deserialize<List<Movie>>(json) ?? new();
        }
        _nextId = _movies.Count > 0 ? _movies.Max(m => m.Id) + 1 : 1;
    }

    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        using (StreamWriter sw = new StreamWriter(_filePath))
        {
            sw.Write(JsonSerializer.Serialize(_movies, options));
        }
    }

    public void Add(string title, string genre, int duration, float rating)
    {
        _movies.Add(new Movie(_nextId++, title, genre, duration, rating));
        Save();
        Console.WriteLine("Movie added.");
    }

    public void Remove(int id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        if (movie == null) { Console.WriteLine("Movie not found."); return; }
        _movies.Remove(movie);

        for (int i = 0; i < _movies.Count; i++)
            _movies[i].Id = i + 1;
        _nextId = _movies.Count + 1;

        Save();
        Console.WriteLine("Movie removed.");
    }

    public void ShowAll()
    {
        if (_movies.Count == 0) { Console.WriteLine("No movies."); return; }
        foreach (var m in _movies) Console.WriteLine(m);
    }

    public void FilterByGenre(string genre)
    {
        var result = _movies.Where(m => m.Genre.ToLower() == genre.ToLower());
        foreach (var m in result) Console.WriteLine(m);
    }

    public void FilterByRating(float minRating)
    {
        var result = _movies.Where(m => m.Rating >= minRating);
        foreach (var m in result) Console.WriteLine(m);
    }

    public void TopByRating()
    {
        var result = _movies.OrderByDescending(m => m.Rating).Take(3);
        foreach (var m in result) Console.WriteLine(m);
    }

    public Movie GetById(int id) => _movies.FirstOrDefault(m => m.Id == id);
    public List<Movie> GetAll() => _movies;
}