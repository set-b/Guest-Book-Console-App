using GuestBookLibrary;

namespace ConsoleUI;

// Capture info about each guest
// Info to capture: First name, Last name, Message to the host
// Once done, loop through each guest and print their info (first name, last name, message)

class Program
{
    private static GuestBookModel guestBook = new GuestBookModel();
    private static string moreGuestsComing = string.Empty;
    private static string userInput = string.Empty;
    static void Main(string[] args)
    {
        bool runApplication = StartupMessage();

        RunApplication(runApplication);

        guestBook.PrintGuests();

        Console.ReadLine();
    }

    public static bool StartupMessage()
    {
        Console.WriteLine("Welcome to the guestbook application!");
        Console.WriteLine("Press any key to continue, or 'q' to quit.");

        ConsoleKey userInput = Console.ReadKey().Key;

        return userInput != ConsoleKey.Q;
    }

    public static void RunApplication(bool runApplication) { 
        while (runApplication)
        {
            string firstName = RequestData.RetrieveData("What is the guest's first name?");
            string lastName = RequestData.RetrieveData("What is the guest's last name?");
            string messageToHost = RequestData.RetrieveData("What would the guest like to say to the host?");

            guestBook.AddGuest(firstName, lastName, messageToHost);

            runApplication = RequestData.ContinueRunning(userInput, moreGuestsComing);
        }
    }
}
