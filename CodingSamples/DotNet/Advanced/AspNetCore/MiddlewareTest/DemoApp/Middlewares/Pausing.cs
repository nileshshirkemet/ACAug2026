namespace DemoApp.Middlewares;

//a middleware is implemented as a class which must include
//1: a constructor whose first parameter is of RequestDelegate type
//2: an Invoke method with one parameter of HttpContext type

public class Pausing(RequestDelegate next)
{
    private DateTime recent;

    public async Task Invoke(HttpContext context)
    {
        var current = DateTime.Now;
        if(current - recent >= TimeSpan.FromSeconds(3))
        {
            await next.Invoke(context);
            recent = current;
        }
        else
        {
            context.Response.StatusCode = 503; //service not available
        }
    }

}