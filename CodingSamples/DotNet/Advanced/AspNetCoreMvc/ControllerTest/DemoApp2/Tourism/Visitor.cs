using System.Text.Json.Serialization;

namespace DemoApp.Tourism;

public class Visitor
{
    //persistent properties

    public string Id { get; set; }

    public int VisitCount { get; set; }

    public DateTime LastVisit { get; set; }

    [JsonIgnore]
    public int Rating { get; set; } = 5;

    //computed properties

    public string Stars => new ('*', Rating);
}