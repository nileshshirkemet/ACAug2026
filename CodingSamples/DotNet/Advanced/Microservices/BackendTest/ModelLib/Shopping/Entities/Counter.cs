namespace Shopping.Entities;

class Counter
{
    public string Id { get; set; }

    public int CurrentValue { get; set; }

    public int SeedValue { get; set; }

    public int NextId => ++CurrentValue + SeedValue;
}
