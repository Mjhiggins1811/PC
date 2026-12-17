namespace PC.Utils;

public class DataBaseConnection
{
    private string _connectionString;

    public DataBaseConnection(string connectionString)
    {
        _connectionString = connectionString;

        Reader = new(_connectionString);
        Writer = new(_connectionString);
    }

    public DataReader Reader;
    public DataWriter Writer;
}