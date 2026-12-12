namespace DemoApp.Endpoints;

public class Greeting
{
    public static async Task Welcome(HttpResponse response)
    {
        await response.WriteAsync($"""
        <html>
            <head>
                <title>DemoApp`</title>
            </head>
            <body>
                <h1>Welcome Visitor</h1>
                <b>Current Time: </b>{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
            </body>
        </html>
        """);
    }

    public static async Task Hello(HttpResponse response, string user = "Friend")
    {
        await response.WriteAsync($"""
        <html>
            <head>
                <title>DemoApp`</title>
            </head>
            <body>
                <h1>Hello {user}</h1>
                <b>Your Passcode: </b>{Random.Shared.Next(100000, 1000000)}
            </body>
        </html>
        """);
    }
}