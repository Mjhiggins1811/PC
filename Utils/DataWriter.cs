using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace PC.Utils;

public class DataWriter
{
    private string _connectionString;

    public DataWriter(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    public bool InsertFile<T>(Models.File<T> file)
    {
        using var connection = new SqliteConnection(_connectionString);


        
        return true;
    }

    public bool InsertFolder(Models.Folder folder)
    {
        
        return true;
    }

    public bool UpdateFile<T>(Models.File<T> file)
    {

        return true;
    }

    public bool UpdateFolder(Models.Folder folder)
    {
        return true;
    }

}