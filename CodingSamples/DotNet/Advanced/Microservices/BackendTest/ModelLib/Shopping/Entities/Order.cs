namespace Shopping.Entities;

public class Order
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public string CustomerId { get; set; }

    public int ProductNo { get; set; }

    public int Quantity { get; set; }

    public string OrderDateAsString => OrderDate.ToString("yyyy-MM-dd");
}
