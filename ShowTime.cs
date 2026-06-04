public class Showtime
{
    public int Id { get; set; }
    public Movie Movie { get; set; }
    public Hall Hall { get; set; }
    public DateTime StartTime { get; set; }
    public decimal Price { get; set; }

    public Showtime(int id, Movie movie, Hall hall, DateTime startTime, decimal price)
    {
        Id = id;
        Movie = movie;
        Hall = hall;
        StartTime = startTime;
        Price = price;
    }

    public override string ToString() =>
        $"[{Id}] {Movie.Title} | {Hall.Name} | {StartTime} | Price: {Price}";
}