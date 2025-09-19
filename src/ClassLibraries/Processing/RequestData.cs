namespace GuestBookLibrary;

public static class RequestData
{
    public static string RetrieveData(string message)
    {
        string? userInput = string.Empty;
        string data = string.Empty;

        while(data == string.Empty)
        {
            Console.WriteLine(message);
            userInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(userInput))
            {
                data = userInput;
            }
        }

        return data;
    }

    public static bool ContinueRunning(string? userInput, string moreGuestsComing)
    {
        do
        {
            Console.WriteLine("Would you like to continue adding guests? yes/no");

            userInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(userInput))
            {
                moreGuestsComing = userInput;
                if (moreGuestsComing.ToLower() == "no")
                {
                    bool runApplication = false;
                    return runApplication;
                }
            }
        }
        while (moreGuestsComing == string.Empty);

        return true;
    }
}
