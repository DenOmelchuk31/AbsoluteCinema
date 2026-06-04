public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
    public int Duration { get; set; }
    public float Rating { get; set; }

    public Movie(int id, string title, string genre, int duration, float rating)
    {
        Id = id;
        Title = title;
        Genre = genre;
        Duration = duration;
        Rating = rating;
    }

    public override string ToString() =>
        $"[{Id}] {Title,-30} | {Genre,-25} | {Duration,3} min | Rating (IMDB): {Rating}";
}