namespace BonSucre
{
    public class DbStructure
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
}
