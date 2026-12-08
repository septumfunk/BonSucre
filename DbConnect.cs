using Microsoft.Data.SqlClient;

namespace BonSucre
{
    public static class BonSucreDB
    {
        // change to local server
        private const string ConnectionString =
            @"Server=localhost;Database=BonSucre;Integrated Security=true;TrustServerCertificate=true";

        public static SqlConnection GetConnection()
            => new SqlConnection(ConnectionString);
    }

    public static class CustomerDB
    {
        public static void AddCustomer(DbStructure customer)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO Customers (Name, Email, DateOfBirth) VALUES (@name, @email, @dob)", conn);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@email", customer.Email);
            cmd.Parameters.AddWithValue("@dob", customer.DateOfBirth);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static List<DbStructure> GetAllCustomers()
        {
            var customers = new List<DbStructure>();
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "SELECT CustomerId, Name, Email, DateOfBirth FROM Customers ORDER BY Name", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                customers.Add(new DbStructure
                {
                    CustomerId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Email = reader.GetString(2),
                    DateOfBirth = reader.GetDateTime(3),
                });
            }
            return customers;
        }
    }

    public static class DessertDB
    {
        public static void AddDessert(Dessert dessert)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO Desserts (Name, Price, Category) VALUES (@name, @price, @category)", conn);
            cmd.Parameters.AddWithValue("@name", dessert.Name);
            cmd.Parameters.AddWithValue("@price", dessert.Price);
            cmd.Parameters.AddWithValue("@category", dessert.Category);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static List<Dessert> GetAllDesserts()
        {
            var desserts = new List<Dessert>();
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "SELECT DessertId, Name, Price, Category FROM Desserts ORDER BY Name", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                desserts.Add(new Dessert
                {
                    DessertId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = Convert.ToDouble(reader.GetValue(2)),
                    Category = reader.GetString(3),
                });
            }
            return desserts;
        }
    }

    public static class ReviewDB
    {
        public static void AddReview(Review review)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "INSERT INTO Reviews (CustomerId, DessertId, Score, Date) VALUES (@customerId, @dessertId, @score, @date)", conn);
            cmd.Parameters.AddWithValue("@customerId", review.CustomerId);
            cmd.Parameters.AddWithValue("@dessertId", review.DessertId);
            cmd.Parameters.AddWithValue("@score", review.Score);
            cmd.Parameters.AddWithValue("@date", DateTime.Today);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
