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

    public static async Task Hello(HttpRequest request, HttpResponse response, string user = "Friend")
    {
        if(request.HasFormContentType)
        {
            user = request.Form["person"];
            if(user.Length == 0)
                user = "Guest";
        }
        var session = request.HttpContext.Session;
        int count = session.GetInt32(user) ?? 1;
        session.SetInt32(user, count + 1);
        await response.WriteAsync($"""
        <html>
            <head>
                <title>DemoApp</title>
            </head>
            <body>
                <h1>Hello {user}</h1>
                <b>Number of Greetings: </b>{count}
            </body>
        </html>
        """);
    }
}