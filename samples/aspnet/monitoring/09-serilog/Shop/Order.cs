namespace Shop;

public record Customer(int Id, string Email, string CardNumber);

public record Order(Customer Customer, decimal Total, string[] Items);
