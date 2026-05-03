using System;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Data.SqlClient;

public class DatabaseConnection
{
    private static DatabaseConnection _instance;
    private static readonly object _lock = new object();

    // blokada dostępu do Query
    private static readonly object _queryLock = new object();

    private static bool _isBusy = false;

    private readonly string _connectionString;

    private DatabaseConnection()
    {
        _connectionString = "Server=localhost;Database=MyDb;Trusted_Connection=True;TrustServerCertificate=True;";
        Console.WriteLine("Tworzenie instancji DatabaseConnection");
    }

    public static DatabaseConnection Instance
    {
        get
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new DatabaseConnection();
                }
                return _instance;
            }
        }
    }

    public void Query(string sql)
    {
        lock (_queryLock)
        {
            if (_isBusy)
            {
                Console.WriteLine("Baza danych jest zajęta. Odrzucono zapytanie.");
                return;
            }

            _isBusy = true;

            try
            {
                Console.WriteLine($"Wykonywanie: {sql}");

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                Thread.Sleep(1000); // symulacja pracy
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd: {ex.Message}");
            }
            finally
            {
                _isBusy = false;
            }
        }
    }
}
class Program
{
    static void Main()
    {
        DatabaseConnection db1 = DatabaseConnection.Instance;
        db1.Query("SELECT * FROM Users");

        DatabaseConnection db2 = DatabaseConnection.Instance;
        db2.Query("DELETE FROM Orders WHERE id = 1");

        Console.WriteLine(ReferenceEquals(db1, db2)); // Powinno zwrócić true

    }
}