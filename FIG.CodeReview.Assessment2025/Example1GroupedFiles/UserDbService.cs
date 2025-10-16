using Microsoft.Extensions.Configuration;

/*a class that handles DB connection using connection string from config file, which creates an
instance of UserDB_Service and provides it to other services via dependency injection
*/
public class UserDbService
{
    public string ConnectionString{ get; }

    public UserDbService(IConfiguration configuration)
    {
        // Fetch the connection string from configuration
        ConnectionString = configuration.GetConnectionString("UserDB")
        ?? throw new InvalidOperationException("Connection string 'UserDB' not found in Configuration.");
    }

    // Other methods to interact with the database can be added here
}