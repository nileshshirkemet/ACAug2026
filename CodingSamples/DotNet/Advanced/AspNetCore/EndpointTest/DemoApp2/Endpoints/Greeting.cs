using DemoApp.Services;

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
                <p>
                    <form method="post" action="Login">
                        <b>Name:</b>
                        <input name="person" />
                        <input type="submit" value="Sign In" />
                    </form>
                </p>
            </body>
        </html>
        """);
    }

    public static async Task Hello(HttpResponse response, HttpRequest request, ISimpleCounter counting)
    {
        string user = request.Form["person"];
        if(user.Length == 0)
            user = "Friend";
        await response.WriteAsync($"""
        <html>
            <head>
                <title>DemoApp`</title>
            </head>
            <body>
                <h1>Hello {user}</h1>
                <b>Number of Greetings: </b>{counting.CountNext(user)}
            </body>
        </html>
        """);
    }
}