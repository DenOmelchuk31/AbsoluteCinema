using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

public class TicketData
{
    public int Id { get; set; }
    public int ShowtimeId { get; set; }
    public int SeatNumber { get; set; }
    public string BuyerName { get; set; }
}

public class TicketService : ITicketRepository
{
    private static TicketService _instance;

    public static TicketService Instance
    {
        get
        {
            if (_instance == null)
                _instance = new TicketService();
            return _instance;
        }
    }

    private List<Ticket> _tickets = new();
    private int _nextId = 1;
    private string _filePath = "tickets.json";

    private TicketService() { }

    public void Load(ShowtimeService showtimeService)
    {
        if (!File.Exists(_filePath)) return;

        using (StreamReader sr = new StreamReader(_filePath))
        {
            string json = sr.ReadToEnd();
            var data = JsonSerializer.Deserialize<List<TicketData>>(json) ?? new();

            foreach (var d in data)
            {
                var showtime = showtimeService.GetById(d.ShowtimeId);
                if (showtime == null) continue;
                _tickets.Add(new Ticket(d.Id, showtime, d.SeatNumber, d.BuyerName));
            }
        }
        _nextId = _tickets.Count > 0 ? _tickets.Max(t => t.Id) + 1 : 1;
    }

    private void Save()
    {
        var data = _tickets.Select(t => new TicketData
        {
            Id = t.Id,
            ShowtimeId = t.Showtime.Id,
            SeatNumber = t.SeatNumber,
            BuyerName = t.BuyerName
        }).ToList();

        var options = new JsonSerializerOptions { WriteIndented = true };
        using (StreamWriter sw = new StreamWriter(_filePath))
        {
            sw.Write(JsonSerializer.Serialize(data, options));
        }
    }

    public bool ValidateSeats(Showtime showtime, string seatsInput, out List<int> validSeats)
    {
        validSeats = new List<int>();
        var parts = seatsInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool allGood = true;

        foreach (var part in parts)
        {
            if (!int.TryParse(part, out int seatNumber))
            {
                Console.WriteLine($"Invalid seat: {part}");
                allGood = false;
                continue;
            }

            bool taken = _tickets.Any(t => t.Showtime.Id == showtime.Id && t.SeatNumber == seatNumber);
            if (taken) { Console.WriteLine($"Seat {seatNumber} is already taken."); allGood = false; continue; }

            bool validSeat = seatNumber >= 1 && seatNumber <= showtime.Hall.SeatsCount;
            if (!validSeat) { Console.WriteLine($"Seat {seatNumber} is invalid."); allGood = false; continue; }

            validSeats.Add(seatNumber);
        }

        return allGood;
    }

    public void BuyMultiple(Showtime showtime, List<int> seats, string buyerName)
    {
        foreach (var seatNumber in seats)
            _tickets.Add(new Ticket(_nextId++, showtime, seatNumber, buyerName));

        Save();
        Console.WriteLine($"{seats.Count} ticket(s) purchased.");
    }

    public void CancelMultiple(string idsInput)
    {
        var parts = idsInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int cancelled = 0;

        foreach (var part in parts)
        {
            if (!int.TryParse(part, out int id))
            {
                Console.WriteLine($"Invalid ID: {part}");
                continue;
            }

            var ticket = _tickets.FirstOrDefault(t => t.Id == id);
            if (ticket == null) { Console.WriteLine($"Ticket {id} not found."); continue; }

            _tickets.Remove(ticket);
            cancelled++;
        }

        if (cancelled > 0)
        {
            Save();
            Console.WriteLine($"{cancelled} ticket(s) cancelled.");
        }
    }

    public void ShowByBuyer(string buyerName)
    {
        var result = _tickets.Where(t => t.BuyerName.ToLower() == buyerName.ToLower());
        if (!result.Any()) { Console.WriteLine("No tickets found."); return; }
        foreach (var t in result) Console.WriteLine(t);
    }

    public void ShowSoldCount(int showtimeId)
    {
        int count = _tickets.Count(t => t.Showtime.Id == showtimeId);
        Console.WriteLine($"Tickets sold: {count}");
    }

    public List<Ticket> GetByBuyer(string buyerName)
    {
        return _tickets.Where(t => t.BuyerName.ToLower() == buyerName.ToLower()).ToList();
    }

    public List<Ticket> GetAll() => _tickets;
}