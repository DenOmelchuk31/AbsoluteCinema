using System;
using System.Collections.Generic;

public interface IShowtimeRepository
{
    void Add(Movie movie, Hall hall, DateTime startTime, int price);
    void Remove(int id);
    void ShowAll();
    void ShowByMovie(int movieId);
    void ShowToday();
    void ShowFreeSeats(int showtimeId, List<Ticket> tickets);
    Showtime GetById(int id);
    List<Showtime> GetAll();
}