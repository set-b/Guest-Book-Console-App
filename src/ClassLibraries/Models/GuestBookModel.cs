namespace GuestBookLibrary;

public class GuestBookModel
{
    public List<GuestModel> GuestBook = [];

    public void AddGuest(GuestModel guest)
    {
        GuestBook.Add(guest);
        Console.WriteLine(guest.GuestInfo);
        Console.WriteLine("Guest and message has been created!");
    }

    public void AddGuest(string firstName, string lastName, string messageToHost)
    {
        GuestModel guest = new GuestModel(firstName, lastName, messageToHost);
        GuestBook.Add(guest);
        Console.WriteLine(guest.GuestInfo);
        Console.WriteLine("Guest and message has been created!");
    }

    public void PrintGuests()
    {
        if (GuestBook.Count > 0)
        {
            Console.WriteLine("Guest list: ");
            Console.WriteLine();
            foreach (GuestModel guest in GuestBook)
            {
                Console.WriteLine(guest.GuestInfo);
            }
        }
    }
}
