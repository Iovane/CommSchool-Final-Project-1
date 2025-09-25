using CommSchool_Final.Classes;
using Serilog;
using Serilog.Sinks.Graylog;
using Serilog.Sinks.Graylog.Core.Transport;

namespace CommSchool_Final;

class Program
{
    private static User? _currentUser;

    static void Main()
    {
        CreateLogger();
        LoadUserData();
        
        var atm = new Atm(_currentUser!);
        
        var cardValid = atm.ValidateCard();
        var showMenu = false;

        while (!cardValid)
        {
            Console.WriteLine("Please Provide Correct Card Details! \n");
            cardValid = atm.ValidateCard();
        }

        while (!showMenu)
        {
            showMenu = atm.ValidatePin();
            if (!showMenu)
            {
                Console.WriteLine("Please Enter Correct PIN! \n");
            }
        }
        
        while (showMenu)
        {
            showMenu = atm.ShowMenu();
        }
        
        Log.CloseAndFlush();
    }

    private static void CreateLogger()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.Graylog(new GraylogSinkOptions
            {
                HostnameOrAddress = "localhost",
                Port = 12201,
                TransportType = TransportType.Tcp
            })
            .CreateLogger();
        
    }

    private static void LoadUserData()
    {
        _currentUser = new User(
            "John",
            "Doe",
            new Card("4111111111111111", "12/28", 123),
            "1234",
            1000,
            1000,
            1000
        );

        Log.Information("Loaded user data with initial information: {CurrentUserFirstName} {CurrentUserLastName}",
            _currentUser.firstName, _currentUser.lastName);
    }
}