namespace BonSucre
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
    }

    public class Dessert
    {
        public int DessertId { get; set; }
        public string Name { get; set; } = "";
        public double Price { get; set; }
        public string Category { get; set; } = "";
    }

    public class Review
    {
        public int ReviewId { get; set; }
        public int CustomerId { get; set; }
        public int DessertId { get; set; }
        public int Score { get; set; }
    }

    public class ReviewDetail
    {
        public int ReviewId { get; set; }
        public string CustomerName { get; set; } = "";
        public string DessertName { get; set; } = "";
        public double Price { get; set; }
        public int Score { get; set; }
        public DateTime Date { get; set; }
        public string Summary => $"{CustomerName} ({Date:d})";
    }
}
