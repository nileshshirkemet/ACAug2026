package app.components;

import java.io.IOException;
import java.util.Date;

import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;

public class GreetingServlet extends HttpServlet {
    
    @Override
    protected void service(HttpServletRequest request, HttpServletResponse response) throws IOException, ServletException {
        String person = request.getParameter("user");
        if(person == null)
            person = "Friend";
        response.setContentType("text/html");
        response.getWriter().printf("""
            <html>
                <head>
                    <title>DemoApp</title>
                </head>
                <body>
                    <h1>Welcome "%s"</h1>
                    <b>Current Time: </b>%s
                </body>
            </html>
            """, person, new Date());
    } 
}
