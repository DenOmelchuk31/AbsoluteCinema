using System;
using System.IO;

class Program
{
    static MovieService movieService = new();
    static HallService hallService = new();
    static ShowtimeService showtimeService = new();
    static TicketService ticketService = new();
    static string logFile = "cinema_log.txt";

    static void Log(string message)
    {
        using (StreamWriter sw = new StreamWriter(logFile, append: true))
        {
            sw.WriteLine($"[{DateTime.Now}] {message}");
        }
    }

    static void Main()
    {

        showtimeService.Load(movieService, hallService);
        ticketService.Load(showtimeService);

        while (true)
        {
            Console.WriteLine("\n=== Cinema Management System ===");
            Console.WriteLine("1. Movies");
            Console.WriteLine("2. Halls");
            Console.WriteLine("3. Showtimes");
            Console.WriteLine("4. Tickets");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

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
        Console.WriteLine("\n=== Movies ===");
        Console.WriteLine("1. Add movie");
        Console.WriteLine("2. Remove movie");
        Console.WriteLine("3. Show all");
        Console.WriteLine("4. Filter by genre");
        Console.WriteLine("5. Filter by rating");
        Console.WriteLine("6. Top 3 by rating");
        Console.WriteLine("0. Back to main menu");
        Console.Write("Choose: ");

        switch (Console.ReadLine())
        {
            case "1":
                Console.Write("Title: "); string title = Console.ReadLine();
                Console.Write("Genre: "); string genre = Console.ReadLine();

                Console.Write("Duration (min): ");
                if (!int.TryParse(Console.ReadLine(), out int duration))
                {
                    Console.WriteLine("Invalid duration.");
                    break;
                }

                Console.Write("Rating (IMDB): ");
                if (!float.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float rating))
                {
                    Console.WriteLine("Invalid rating.");
                    break;
                }

                movieService.Add(title, genre, duration, rating);
                Log($"Movie added: {title} | {genre} | {duration} min | {rating}");
                break;

            case "2":
                Console.Write("Movie ID: ");
                if (!int.TryParse(Console.ReadLine(), out int removeId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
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
                if (!float.TryParse(Console.ReadLine(), out float minRating))
                {
                    Console.WriteLine("Invalid rating.");
                    break;
                }
                movieService.FilterByRating(minRating);
                break;

            case "6":
                movieService.TopByRating();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    static void HallsMenu()
    {
        Console.WriteLine("\n=== Halls ===");
        Console.WriteLine("1. Add hall");
        Console.WriteLine("2. Remove hall");
        Console.WriteLine("3. Show all");
        Console.WriteLine("0. Back to main menu");
        Console.Write("Choose: ");

        switch (Console.ReadLine())
        {
            case "1":
                Console.Write("Name: "); string name = Console.ReadLine();

                Console.Write("Seats count: ");
                if (!int.TryParse(Console.ReadLine(), out int seats))
                {
                    Console.WriteLine("Invalid seats count.");
                    break;
                }

                hallService.Add(name, seats);
                Log($"Hall added: {name} | Seats: {seats}");
                break;

            case "2":
                Console.Write("Hall ID: ");
                if (!int.TryParse(Console.ReadLine(), out int removeHallId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                hallService.Remove(removeHallId);
                Log($"Hall removed: ID {removeHallId}");
                break;

            case "3":
                hallService.ShowAll();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    static void ShowtimesMenu()
    {
        Console.WriteLine("\n=== Showtimes ===");
        Console.WriteLine("1. Add showtime");
        Console.WriteLine("2. Remove showtime");
        Console.WriteLine("3. Show all");
        Console.WriteLine("4. Show by movie");
        Console.WriteLine("5. Show today");
        Console.WriteLine("6. Show free seats");
        Console.WriteLine("0. Back to main menu");
        Console.Write("Choose: ");

        switch (Console.ReadLine())
        {
            case "1":
                Console.Write("Movie ID: ");
                if (!int.TryParse(Console.ReadLine(), out int movieId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                var movie = movieService.GetById(movieId);
                if (movie == null) { Console.WriteLine("Movie not found."); break; }

                Console.Write("Hall ID: ");
                if (!int.TryParse(Console.ReadLine(), out int hallId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                var hall = hallService.GetById(hallId);
                if (hall == null) { Console.WriteLine("Hall not found."); break; }

                Console.Write("Start time (yyyy-MM-dd HH:mm): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime time))
                {
                    Console.WriteLine("Invalid date.");
                    break;
                }

                Console.Write("Price: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    Console.WriteLine("Invalid price.");
                    break;
                }

                showtimeService.Add(movie, hall, time, price);
                Log($"Showtime added: {movie.Title} | {hall.Name} | {time} | {price}");
                break;

            case "2":
                Console.Write("Showtime ID: ");
                if (!int.TryParse(Console.ReadLine(), out int removeShowtimeId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                showtimeService.Remove(removeShowtimeId);
                Log($"Showtime removed: ID {removeShowtimeId}");
                break;

            case "3":
                showtimeService.ShowAll();
                break;

            case "4":
                Console.Write("Movie ID: ");
                if (!int.TryParse(Console.ReadLine(), out int filterMovieId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                showtimeService.ShowByMovie(filterMovieId);
                break;

            case "5":
                showtimeService.ShowToday();
                break;

            case "6":
                Console.Write("Showtime ID: ");
                if (!int.TryParse(Console.ReadLine(), out int showtimeId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                showtimeService.ShowFreeSeats(showtimeId, ticketService.GetAll());
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    static void TicketsMenu()
    {
        Console.WriteLine("\n=== Tickets ===");
        Console.WriteLine("1. Buy ticket");
        Console.WriteLine("2. Cancel ticket");
        Console.WriteLine("3. Show by buyer");
        Console.WriteLine("4. Show sold count");
        Console.WriteLine("0. Back to main menu");
        Console.Write("Choose: ");

        switch (Console.ReadLine())
        {
            case "1":
                Console.Write("Showtime ID: ");
                if (!int.TryParse(Console.ReadLine(), out int showtimeId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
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
                    Console.WriteLine("Purchase cancelled. Fix the issues and try again.");
                    showtimeService.ShowFreeSeats(showtimeId, ticketService.GetAll());
                }
                break;


            case "2":
                Console.Write("Ticket ID: ");
                if (!int.TryParse(Console.ReadLine(), out int ticketId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                ticketService.Cancel(ticketId);
                Log($"Ticket cancelled: ID {ticketId}");
                break;

            case "3":
                Console.Write("Buyer name: "); string buyerName = Console.ReadLine();
                ticketService.ShowByBuyer(buyerName);
                break;

            case "4":
                Console.Write("Showtime ID: ");
                if (!int.TryParse(Console.ReadLine(), out int soldShowtimeId))
                {
                    Console.WriteLine("Invalid ID.");
                    break;
                }
                ticketService.ShowSoldCount(soldShowtimeId);
                break;
            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }
}