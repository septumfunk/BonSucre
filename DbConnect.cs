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
        public static void AddCustomer(Customer customer)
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

        public static void UpdateCustomer(Customer customer)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "UPDATE Customers SET Name = @name, Email = @email, DateOfBirth = @dob WHERE CustomerId = @id", conn);
            cmd.Parameters.AddWithValue("@id", customer.CustomerId);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@email", customer.Email);
            cmd.Parameters.AddWithValue("@dob", customer.DateOfBirth);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void DeleteCustomer(int customerId)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "DELETE FROM Reviews WHERE CustomerId = @id; DELETE FROM Customers WHERE CustomerId = @id", conn);
            cmd.Parameters.AddWithValue("@id", customerId);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "SELECT CustomerId, Name, Email, DateOfBirth FROM Customers ORDER BY Name", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                customers.Add(new Customer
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

        public static void UpdateDessert(Dessert dessert)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "UPDATE Desserts SET Name = @name, Price = @price, Category = @category WHERE DessertId = @id", conn);
            cmd.Parameters.AddWithValue("@id", dessert.DessertId);
            cmd.Parameters.AddWithValue("@name", dessert.Name);
            cmd.Parameters.AddWithValue("@price", dessert.Price);
            cmd.Parameters.AddWithValue("@category", dessert.Category);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static void DeleteDessert(int dessertId)
        {
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "DELETE FROM Reviews WHERE DessertId = @id; DELETE FROM Desserts WHERE DessertId = @id", conn);
            cmd.Parameters.AddWithValue("@id", dessertId);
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

        public static List<ReviewDetail> GetReviewsForDessert(int dessertId)
        {
            var reviews = new List<ReviewDetail>();
            using var conn = BonSucreDB.GetConnection();
            using var cmd = new SqlCommand(
                "SELECT r.ReviewId, c.Name, d.Name, d.Price, r.Score, r.Date FROM Reviews r " +
                "JOIN Customers c ON c.CustomerId = r.CustomerId " +
                "JOIN Desserts d ON d.DessertId = r.DessertId " +
                "WHERE r.DessertId = @id ORDER BY r.Date, r.ReviewId", conn);
            cmd.Parameters.AddWithValue("@id", dessertId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                reviews.Add(new ReviewDetail
                {
                    ReviewId = reader.GetInt32(0),
                    CustomerName = reader.GetString(1),
                    DessertName = reader.GetString(2),
                    Price = Convert.ToDouble(reader.GetValue(3)),
                    Score = reader.GetInt32(4),
                    Date = reader.GetDateTime(5),
                });
            }
            return reviews;
        }
    }
}