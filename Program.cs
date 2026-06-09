using System;
using System.IO;

class Program
{
    static MovieService movieService = MovieService.Instance;
    static HallService hallService = HallService.Instance;
    static ShowtimeService showtimeService = ShowtimeService.Instance;
    static TicketService ticketService = TicketService.Instance;
    static string logFile = "cinema_log.txt";

    static void Log(string message)
    {
        using (StreamWriter sw = new StreamWriter(logFile, append: true))
        {
            sw.WriteLine($"[{DateTime.Now}] {message}");
        }
    }

    static void PrintMenu(string title, string[] options)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"=== {title} ===");
        Console.ResetColor();

        ConsoleColor[] colors = {
        ConsoleColor.Cyan,
        ConsoleColor.Green,
        ConsoleColor.Yellow,
        ConsoleColor.Magenta,
        ConsoleColor.Red,
        ConsoleColor.Blue,
        ConsoleColor.DarkYellow
    };

        for (int i = 0; i < options.Length; i++)
        {
            Console.ForegroundColor = colors[i % colors.Length];
            Console.WriteLine($"  {options[i][0]}. {options[i].Substring(1)}");
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.Write("Choose: ");
    }

    static void Main()
    {
        showtimeService.Load(movieService, hallService);
        ticketService.Load(showtimeService);

        while (true)
        {
            PrintMenu("Cinema Management System", new[]
            {
                "1 Movies",
                "2 Halls",
                "3 Showtimes",
                "4 Tickets",
                "0 Exit"
            });

            switch (Console.ReadLine())
            {
                case "1": MoviesMenu(); break;
                case "2": HallsMenu(); break;
                case "3": ShowtimesMenu(); break;
                case "4": TicketsMenu(); break;
                case "0": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void MoviesMenu()
    {
        while (true)
        {
            PrintMenu("Movies", new[]
            {
                "1 Add movie",
                "2 Remove movie",
                "3 Show all",
                "4 Filter by genre",
                "5 Filter by rating",
                "6 Top 3 by rating",
                "0 Back to main menu"
            });

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Title: "); string title = Console.ReadLine();
                    Console.Write("Genre: "); string genre = Console.ReadLine();
                    Console.Write("Duration (min): ");
                    if (!int.TryParse(Console.ReadLine(), out int duration)) { Console.WriteLine("Invalid duration."); break; }
                    Console.Write("Rating (IMDB): ");
                    string ratingInput = Console.ReadLine().Replace(',', '.');
                    if (!float.TryParse(ratingInput, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float rating)) { Console.WriteLine("Invalid rating."); break; }
                    movieService.Add(title, genre, duration, rating);
                    Log($"Movie added: {title} | {genre} | {duration} min | {rating}");
                    break;

                case "2":
                    Console.Write("Movie ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int removeId)) { Console.WriteLine("Invalid ID."); break; }
                    movieService.Remove(removeId);
                    Log($"Movie removed: ID {removeId}");
                    break;

                case "3":
                    movieService.ShowAll();
                    break;

                case "4":
                    Console.Write("Genre: "); string filterGenre = Console.ReadLine();
                    movieService.FilterByGenre(filterGenre);
                    break;

                case "5":
                    Console.Write("Min rating: ");
                    string minRatingInput = Console.ReadLine().Replace(',', '.');
                    if (!float.TryParse(minRatingInput, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float minRating)) { Console.WriteLine("Invalid rating."); break; }
                    movieService.FilterByRating(minRating);
                    break;

                case "6":
                    movieService.TopByRating();
                    break;

                case "0": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void HallsMenu()
    {
        while (true)
        {
            PrintMenu("Halls", new[]
            {
                "1 Add hall",
                "2 Remove hall",
                "3 Show all",
                "0 Back to main menu"
            });

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Name: "); string name = Console.ReadLine();
                    Console.Write("Seats count: ");
                    if (!int.TryParse(Console.ReadLine(), out int seats)) { Console.WriteLine("Invalid seats count."); break; }
                    hallService.Add(name, seats);
                    Log($"Hall added: {name} | Seats: {seats}");
                    break;

                case "2":
                    Console.Write("Hall ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int removeHallId)) { Console.WriteLine("Invalid ID."); break; }
                    hallService.Remove(removeHallId);
                    Log($"Hall removed: ID {removeHallId}");
                    break;

                case "3":
                    hallService.ShowAll();
                    break;

                case "0": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void ShowtimesMenu()
    {
        while (true)
        {
            PrintMenu("Showtimes", new[]
            {
                "1 Add showtime",
                "2 Remove showtime",
                "3 Show all",
                "4 Show by movie",
                "5 Show today",
                "6 Show free seats",
                "0 Back to main menu"
            });

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Movie ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int movieId)) { Console.WriteLine("Invalid ID."); break; }
                    var movie = movieService.GetById(movieId);
                    if (movie == null) { Console.WriteLine("Movie not found."); break; }
                    Console.Write("Hall ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int hallId)) { Console.WriteLine("Invalid ID."); break; }
                    var hall = hallService.GetById(hallId);
                    if (hall == null) { Console.WriteLine("Hall not found."); break; }
                    Console.Write("Start time (yyyy-MM-dd HH:mm): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime time)) { Console.WriteLine("Invalid date."); break; }
                    Console.Write("Price: ");
                    if (!int.TryParse(Console.ReadLine(), out int price)) { Console.WriteLine("Invalid price."); break; }
                    showtimeService.Add(movie, hall, time, price);
                    Log($"Showtime added: {movie.Title} | {hall.Name} | {time} | {price}");
                    break;

                case "2":
                    Console.Write("Showtime ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int removeShowtimeId)) { Console.WriteLine("Invalid ID."); break; }
                    showtimeService.Remove(removeShowtimeId);
                    Log($"Showtime removed: ID {removeShowtimeId}");
                    break;

                case "3":
                    showtimeService.ShowAll();
                    break;

                case "4":
                    Console.Write("Movie ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int filterMovieId)) { Console.WriteLine("Invalid ID."); break; }
                    showtimeService.ShowByMovie(filterMovieId);
                    break;

                case "5":
                    showtimeService.ShowToday();
                    break;

                case "6":
                    Console.Write("Showtime ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int showtimeId)) { Console.WriteLine("Invalid ID."); break; }
                    showtimeService.ShowFreeSeats(showtimeId, ticketService.GetAll());
                    break;

                case "0": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    static void TicketsMenu()
    {
        while (true)
        {
            PrintMenu("Tickets", new[]
            {
                "1 Buy ticket",
                "2 Cancel ticket",
                "3 Show by buyer",
                "4 Show sold count",
                "0 Back to main menu"
            });

            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Showtime ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int showtimeId)) { Console.WriteLine("Invalid ID."); break; }
                    var showtime = showtimeService.GetById(showtimeId);
                    if (showtime == null) { Console.WriteLine("Showtime not found."); break; }
                    showtimeService.ShowFreeSeats(showtimeId, ticketService.GetAll());
                    Console.Write("Seat numbers (e.g. 1 2 3): ");
                    string seatsInput = Console.ReadLine();
                    Console.Write("Buyer name: ");
                    string buyer = Console.ReadLine();
                    if (ticketService.ValidateSeats(showtime, seatsInput, out List<int> validSeats))
                    {
                        ticketService.BuyMultiple(showtime, validSeats, buyer);
                        Log($"Tickets purchased: {showtime.Movie.Title} | Seats: {seatsInput} | Buyer: {buyer}");
                    }
                    else
                    {
                        Console.WriteLine("Purchase cancelled.");
                        showtimeService.ShowFreeSeats(showtimeId, ticketService.GetAll());
                    }
                    break;

                case "2":
                    Console.Write("Buyer name: ");
                    string cancelBuyer = Console.ReadLine();
                    var buyerTickets = ticketService.GetByBuyer(cancelBuyer);
                    if (buyerTickets.Count == 0) { Console.WriteLine("No tickets found."); break; }
                    Console.WriteLine();
                    foreach (var t in buyerTickets)
                        Console.WriteLine($"  [{t.Id}] {t.Showtime.Movie.Title} | Seat: {t.SeatNumber} | {t.Showtime.StartTime}");
                    Console.WriteLine();
                    Console.Write("Ticket IDs to cancel (e.g. 1 2 3): ");
                    string idsInput = Console.ReadLine();
                    ticketService.CancelMultiple(idsInput);
                    Log($"Tickets cancelled: {idsInput}");
                    break;

                case "3":
                    Console.Write("Buyer name: ");
                    string buyerName = Console.ReadLine();
                    ticketService.ShowByBuyer(buyerName);
                    break;

                case "4":
                    Console.Write("Showtime ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int soldShowtimeId)) { Console.WriteLine("Invalid ID."); break; }
                    ticketService.ShowSoldCount(soldShowtimeId);
                    break;

                case "0": return;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }
}