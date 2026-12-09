using Microsoft.Data.Sqlite;

namespace DemoApp.Layers.Persistence;

public class WholesaleStore : IInventory
{
    public ItemInfo FetchItem(string name)
    {
        using var connection = new SqliteConnection("Data Source=catalogs/secondary.db");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT Cost, Stock FROM Items WHERE Id='{name}'";
        using var reader = command.ExecuteReader();
        if(reader.Read())
        {
            return new ItemInfo(
                Id: name,
                Cost: reader.GetDouble(0),
                Stock: reader.GetInt32(1)
            );
        }
        return null;
    }

    public void AddNewItem(ItemInfo info)
    {
        using var connection = new SqliteConnection("Data Source=catalogs/secondary.db");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Items VALUES(@id, @cost, @stock)";
        command.Parameters.AddWithValue("@id", info.Id); 
        command.Parameters.AddWithValue("@cost", info.Cost);
        command.Parameters.AddWithValue("@stock", info.Stock);
        command.Transaction = connection.BeginTransaction();
        try
        {
            command.ExecuteNonQuery();
            command.Transaction.Commit();
        }      
        catch
        {
            command.Transaction.Rollback();
        }
    }
}