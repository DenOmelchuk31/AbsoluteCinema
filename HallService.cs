using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class HallService : IHallRepository
{
    private static HallService _instance;

    public static HallService Instance
    {
        get
        {
            if (_instance == null)
                _instance = new HallService();
            return _instance;
        }
    }

    private List<Hall> _halls = new();
    private int _nextId = 1;
    private string _filePath = "halls.json";

    private HallService()
    {
        Load();
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;

        using (StreamReader sr = new StreamReader(_filePath))
        {
            string json = sr.ReadToEnd();
            _halls = JsonSerializer.Deserialize<List<Hall>>(json) ?? new();
        }
        _nextId = _halls.Count > 0 ? _halls.Max(h => h.Id) + 1 : 1;
    }

    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        using (StreamWriter sw = new StreamWriter(_filePath))
        {
            sw.Write(JsonSerializer.Serialize(_halls, options));
        }
    }

    public void Add(string name, int seatsCount)
    {
        _halls.Add(new Hall(_nextId++, name, seatsCount));
        Save();
        Console.WriteLine("Hall added.");
    }

    public void Remove(int id)
    {
        var hall = _halls.FirstOrDefault(h => h.Id == id);
        if (hall == null) { Console.WriteLine("Hall not found."); return; }
        _halls.Remove(hall);

        for (int i = 0; i < _halls.Count; i++)
            _halls[i].Id = i + 1;
        _nextId = _halls.Count + 1;

        Save();
        Console.WriteLine("Hall removed.");
    }

    public void ShowAll()
    {
        if (_halls.Count == 0) { Console.WriteLine("No halls."); return; }
        foreach (var h in _halls) Console.WriteLine(h);
    }

    public Hall GetById(int id) => _halls.FirstOrDefault(h => h.Id == id);
    public List<Hall> GetAll() => _halls;
}