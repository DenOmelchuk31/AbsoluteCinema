using System.Collections.Generic;

public interface IMovieRepository
{
    void Add(string title, string genre, int duration, float rating);
    void Remove(int id);
    void ShowAll();
    void FilterByGenre(string genre);
    void FilterByRating(float minRating);
    void TopByRating();
    Movie GetById(int id);
    List<Movie> GetAll();
}