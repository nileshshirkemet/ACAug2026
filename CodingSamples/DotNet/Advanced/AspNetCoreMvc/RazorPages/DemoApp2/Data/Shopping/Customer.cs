using System.ComponentModel.DataAnnotations.Schema;

namespace DemoApp.Data.Shopping;

[Table("CustomerInfo")]
public class Customer
{
    [Column("UserName")]
    public string Id { get; set; }

    public string Password { get; set; }
}

