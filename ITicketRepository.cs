using System.Collections.Generic;

public interface ITicketRepository
{
    bool ValidateSeats(Showtime showtime, string seatsInput, out List<int> validSeats);
    void BuyMultiple(Showtime showtime, List<int> seats, string buyerName);
    void CancelMultiple(string idsInput);
    void ShowByBuyer(string buyerName);
    void ShowSoldCount(int showtimeId);
    List<Ticket> GetByBuyer(string buyerName);
    List<Ticket> GetAll();
}