using System.Text.Json;
using System.Text.Json.Serialization;
using Serilog;

namespace CommSchool_Final.Classes;

public class FileWriter
{
    public static void SaveUserData(User currentUser)
    {
        const string userFile = @"C:\Users\Kong\RiderProjects\CommSchool_Final\CommSchool-Final-Project-1\Files\userData.json";
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
        var json = JsonSerializer.Serialize(currentUser, options);
        
        File.WriteAllText(userFile, json);
        
        Log.Information("Saved user data to {userFile}", userFile);
    }
}