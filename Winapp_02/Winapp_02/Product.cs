namespace Winapp_02
{
    public class Product
    {
        // Properties
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // Constructor
        public Product(string name, decimal price, int quantity)
        {
            ProductName = name;
            Price = price;
            Quantity = quantity;
        }

        // Method คำนวณราคารวม
        public decimal GetTotalPrice()
        {
            return Price * Quantity;
        }
    }
}