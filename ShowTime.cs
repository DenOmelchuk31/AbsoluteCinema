public class Showtime
{
    public int Id { get; set; }
    public Movie Movie { get; set; }
    public Hall Hall { get; set; }
    public DateTime StartTime { get; set; }
    public int Price { get; set; }

    public Showtime(int id, Movie movie, Hall hall, DateTime startTime, int price)
    {
        Id = id;
        Movie = movie;
        Hall = hall;
        StartTime = startTime;
        Price = price;
    }

    public override string ToString() =>
        $"[{Id}] {Movie.Title,-30} | {Hall.Name,-20} | {StartTime} | Price: {Price}";
}