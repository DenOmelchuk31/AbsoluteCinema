public class Hall
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int SeatsCount { get; set; }

    public Hall(int id, string name, int seatsCount)
    {
        Id = id;
        Name = name;
        SeatsCount = seatsCount;
    }

    public override string ToString() =>
        $"[{Id}] {Name,-20} | Seats: {SeatsCount}";
}