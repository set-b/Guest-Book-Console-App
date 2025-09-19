namespace GuestBookLibrary;

public class GuestModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MessageToHost { get; set; }

    public GuestModel()
    {

    }

    public GuestModel(string firstName, string lastName, string messageToHost)
    {
        FirstName = firstName;
        LastName = lastName;
        MessageToHost = messageToHost;
    }

    public string GuestInfo
    {
        get
        {
          return $"{FirstName} {LastName} {MessageToHost}";
        }
    }
}
