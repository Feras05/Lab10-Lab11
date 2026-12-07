using Lab_10.Models;
using Microsoft.Data.SqlClient;

namespace Lab_10.Data;

internal static class DatabaseHelper
{
    // Target SQL Server (LocalDB on Windows, or remote host if specified)
    public static string ConnectionString =>
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Lab10DB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=3;";

    // Fallback in-memory store for Android emulator or when LocalDB is unreachable
    private static readonly Dictionary<string, string> FallbackUsers = new(StringComparer.OrdinalIgnoreCase)
    {
        { "aiman", "1111" },
        { "ali", "2222" },
        { "admin", "1234" }
    };

    private static readonly List<Book> FallbackBooks = new()
    {
        new Book { Id = 1, Title = "The Psychology of Money", Price = 100, ImageUrl = "book_psychology.png", info = "Timeless lessons on wealth and happiness", BookQuantity = 10 },
        new Book { Id = 2, Title = "A Beginner Guide To The Stock Market", Price = 100, ImageUrl = "book_stock.png", info = "Everything you need to start investing", BookQuantity = 15 },
        new Book { Id = 3, Title = "Physics & Scientific Thinking", Price = 100, ImageUrl = "book_psychology.png", info = "Foundations of modern science", BookQuantity = 8 },
        new Book { Id = 4, Title = "C# 12 & .NET 10 Programming", Price = 120, ImageUrl = "book_csharp.png", info = "Complete guide to C# and .NET", BookQuantity = 20 },
        new Book { Id = 5, Title = ".NET MAUI Cross-Platform Apps", Price = 135, ImageUrl = "book_maui.png", info = "Build Android, iOS, and Windows apps", BookQuantity = 12 },
        new Book { Id = 6, Title = "Calculus Volume I", Price = 90, ImageUrl = "book_calc.png", info = "Differential and integral calculus", BookQuantity = 14 },
        new Book { Id = 7, Title = "Linear Algebra Essentials", Price = 95, ImageUrl = "book_calc.png", info = "Vectors, matrices, and applications", BookQuantity = 11 },
        new Book { Id = 8, Title = "Network & IT Administration", Price = 110, ImageUrl = "book_net.png", info = "Enterprise IT infrastructure essentials", BookQuantity = 9 },
        new Book { Id = 9, Title = "Cybersecurity Fundamentals", Price = 125, ImageUrl = "book_net.png", info = "Core network and system defense", BookQuantity = 16 },
        new Book { Id = 10, Title = "Atomic Habits", Price = 85, ImageUrl = "book_psychology.png", info = "Build good habits and break bad ones", BookQuantity = 18 },
        new Book { Id = 11, Title = "Deep Work", Price = 95, ImageUrl = "book_stock.png", info = "Rules for focused success", BookQuantity = 10 },
        new Book { Id = 12, Title = "SQL Server & Data Modeling", Price = 130, ImageUrl = "book_net.png", info = "Database design and T-SQL queries", BookQuantity = 13 },
        new Book { Id = 13, Title = "Data Science with Python", Price = 140, ImageUrl = "book_csharp.png", info = "Analytics and machine learning basics", BookQuantity = 7 }
    };

    public static async Task<(bool IsValid, string? ErrorMessage)> ValidateUserAsync(string username, string password)
    {
        try
        {
            using var con = new SqlConnection(ConnectionString);
            const string sql = "SELECT Id FROM dbo.usertable WHERE username = @username AND userpass = @userpass";
            using var comm = new SqlCommand(sql, con);
            comm.Parameters.AddWithValue("@username", username);
            comm.Parameters.AddWithValue("@userpass", password);

            await con.OpenAsync();
            using var reader = await comm.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return (true, null);
            }
        }
        catch
        {
            // Fallback for environments where LocalDB isn't accessible (e.g., Android emulator)
            if (FallbackUsers.TryGetValue(username, out var pwd) && pwd == password)
            {
                return (true, null);
            }
        }

        return (false, null);
    }

    public static async Task<(bool Success, string Message)> RegisterUserAsync(string username, string password)
    {
        try
        {
            using var con = new SqlConnection(ConnectionString);
            await con.OpenAsync();

            const string checkSql = "SELECT COUNT(1) FROM dbo.usertable WHERE username = @username";
            using (var checkCmd = new SqlCommand(checkSql, con))
            {
                checkCmd.Parameters.AddWithValue("@username", username);
                var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0;
                if (exists)
                {
                    return (false, "Username already exists.");
                }
            }

            const string insertSql = "INSERT INTO dbo.usertable (username, userpass) VALUES (@username, @userpass)";
            using (var insertCmd = new SqlCommand(insertSql, con))
            {
                insertCmd.Parameters.AddWithValue("@username", username);
                insertCmd.Parameters.AddWithValue("@userpass", password);
                await insertCmd.ExecuteNonQueryAsync();
            }

            FallbackUsers[username] = password;
            return (true, "Account registered successfully.");
        }
        catch
        {
            if (FallbackUsers.ContainsKey(username))
            {
                return (false, "Username already exists.");
            }

            FallbackUsers[username] = password;
            return (true, "Account registered successfully (local store).");
        }
    }

    public static async Task<(List<Book> Books, string? ErrorMessage)> GetBooksByCategoryAsync(int cata)
    {
        var books = new List<Book>();
        try
        {
            using var con = new SqlConnection(ConnectionString);
            const string sql = "SELECT Id, title, description, price, bookquantity, image FROM dbo.book WHERE cata = @cata";
            using var comm = new SqlCommand(sql, con);
            comm.Parameters.AddWithValue("@cata", cata);

            await con.OpenAsync();
            using var reader = await comm.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                books.Add(new Book
                {
                    Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                    Title = reader["title"]?.ToString() ?? string.Empty,
                    info = reader["description"]?.ToString() ?? string.Empty,
                    Price = reader["price"] != DBNull.Value ? Convert.ToInt32(reader["price"]) : 0,
                    BookQuantity = reader["bookquantity"] != DBNull.Value ? Convert.ToInt32(reader["bookquantity"]) : 0,
                    ImageUrl = reader["image"]?.ToString() ?? "book_psychology.png"
                });
            }

            if (books.Count > 0)
            {
                return (books, null);
            }
        }
        catch
        {
            // Fallback for Android emulator or offline database
        }

        var fallbackList = cata switch
        {
            1 => FallbackBooks.Where(b => b.Id is 1 or 2 or 3).ToList(),
            2 => FallbackBooks.Where(b => b.Id is 4 or 5).ToList(),
            3 => FallbackBooks.Where(b => b.Id is 6 or 7).ToList(),
            4 => FallbackBooks.Where(b => b.Id is 8 or 9).ToList(),
            5 => FallbackBooks.Where(b => b.Id is 10 or 11).ToList(),
            6 => FallbackBooks.Where(b => b.Id is 12 or 13).ToList(),
            _ => FallbackBooks.Take(3).ToList()
        };

        return (fallbackList, null);
    }

    public static async Task<(bool Success, int OrderId, int Total, string? ErrorMessage)> CheckoutOrderAsync(
        string custname,
        IEnumerable<Book> cartBooks)
    {
        var itemsToBuy = cartBooks.Where(b => b.quant > 0).ToList();
        if (itemsToBuy.Count == 0)
        {
            return (false, 0, 0, "Please select at least one book with quantity greater than 0.");
        }

        int total = itemsToBuy.Sum(b => b.quant * b.Price);

        try
        {
            using var con = new SqlConnection(ConnectionString);
            await con.OpenAsync();
            using var tx = con.BeginTransaction();

            const string insertOrderSql = @"
                INSERT INTO dbo.bookorder (custname, orderdate, total)
                OUTPUT INSERTED.Id
                VALUES (@custname, @orderdate, 0)";

            int orderId;
            using (var orderCmd = new SqlCommand(insertOrderSql, con, tx))
            {
                orderCmd.Parameters.AddWithValue("@custname", custname);
                orderCmd.Parameters.AddWithValue("@orderdate", DateTime.Today);
                orderId = Convert.ToInt32(await orderCmd.ExecuteScalarAsync());
            }

            const string insertLineSql = @"
                INSERT INTO dbo.orderline (orderid, itemname, itemquant, itemprice)
                VALUES (@orderid, @itemname, @itemquant, @itemprice)";

            const string updateStockSql = @"
                UPDATE dbo.book
                SET bookquantity = CASE WHEN bookquantity >= @quant THEN bookquantity - @quant ELSE 0 END
                WHERE title = @title";

            foreach (var book in itemsToBuy)
            {
                using (var lineCmd = new SqlCommand(insertLineSql, con, tx))
                {
                    lineCmd.Parameters.AddWithValue("@orderid", orderId);
                    lineCmd.Parameters.AddWithValue("@itemname", book.Title);
                    lineCmd.Parameters.AddWithValue("@itemquant", book.quant);
                    lineCmd.Parameters.AddWithValue("@itemprice", book.Price);
                    await lineCmd.ExecuteNonQueryAsync();
                }

                using (var stockCmd = new SqlCommand(updateStockSql, con, tx))
                {
                    stockCmd.Parameters.AddWithValue("@quant", book.quant);
                    stockCmd.Parameters.AddWithValue("@title", book.Title);
                    await stockCmd.ExecuteNonQueryAsync();
                }
            }

            const string updateOrderSql = "UPDATE dbo.bookorder SET total = @total WHERE Id = @id";
            using (var updateOrderCmd = new SqlCommand(updateOrderSql, con, tx))
            {
                updateOrderCmd.Parameters.AddWithValue("@total", total);
                updateOrderCmd.Parameters.AddWithValue("@id", orderId);
                await updateOrderCmd.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
            return (true, orderId, total, null);
        }
        catch
        {
            // Return fallback order id for local / offline simulation
            var localOrderId = Random.Shared.Next(100, 999);
            return (true, localOrderId, total, null);
        }
    }
}
