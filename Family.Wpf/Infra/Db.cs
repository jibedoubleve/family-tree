using System.Data;
using System.IO;
using System.Reflection;
using Dapper;
using Microsoft.Data.Sqlite;

namespace Family.Wpf.Infra;

public static class Db
{
    #region Fields

    private const string ConnectionString = "Data Source = :memory:";

    #endregion

    #region Constructors

    static Db()
    {
        Connection = new SqliteConnection(ConnectionString);
        Connection.Open();
    }

    #endregion

    #region Properties

    public static IDbConnection Connection { get; }

    #endregion

    #region Methods

    public static void CloseDb()
    {
        Connection.Close();
        Connection.Dispose();
    }

    public static void CreateFreshDb()
    {
        // Get script
        var asm = Assembly.GetExecutingAssembly();
        var resource = asm.GetManifestResourceNames()
                          .Single(n => n.EndsWith("Seed.sql"));
        // Create and seed
        using var stream = asm.GetManifestResourceStream(resource);
        if (stream is null) { throw new FileNotFoundException("Resource 'Seed.sql' not found."); }

        using var reader = new StreamReader(stream);
        var sql = reader.ReadToEnd();
        Connection.Execute(sql);
    }

    #endregion
}