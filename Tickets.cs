public class Ticket
{
    public int Id { get; set; }
    public Showtime Showtime { get; set; }
    public int SeatNumber { get; set; }
    public string BuyerName { get; set; }

    public Ticket(int id, Showtime showtime, int seatNumber, string buyerName)
    {
        Id = id;
        Showtime = showtime;
        SeatNumber = seatNumber;
        BuyerName = buyerName;
    }

    public override string ToString() =>
        $"[{Id}] {Showtime.Movie.Title,-30} | Seat: {SeatNumber,3} | Buyer: {BuyerName}";
}