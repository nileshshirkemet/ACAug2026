using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApp.Shopping;

[Table("CustomerInfo")]
public class Customer
{
    [Column("UserName")]
    public string Id { get; set; }

    public decimal Credit { get; set; }

    //navigation property (one-to-many relationship)
    public ICollection<Order> Orders { get; set; } = [];
}
