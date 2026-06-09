using System.Collections.Generic;

public interface IHallRepository
{
    void Add(string name, int seatsCount);
    void Remove(int id);
    void ShowAll();
    Hall GetById(int id);
    List<Hall> GetAll();
}