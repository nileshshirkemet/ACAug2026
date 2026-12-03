namespace DemoApp.Shopping;

public record Customer(string Id, decimal Purchase, int Rating)
{
    //expresion bodied method with targeted type new expression
    public string Stars() => new ('*', Rating);

}