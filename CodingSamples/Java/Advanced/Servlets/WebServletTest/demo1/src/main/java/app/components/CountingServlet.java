package app.components;

import java.io.IOException;

import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import jakarta.servlet.http.HttpSession;

@WebServlet("/Login")
public class CountingServlet extends HttpServlet {

    @Override
    protected void doPost(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
        String person = request.getParameter("user");
        if(person.length() == 0)
            person = "Visitor";
        HttpSession session = request.getSession(true);
        Integer count = (Integer)session.getAttribute(person);
        if(count == null)
            count = 1;
        session.setAttribute(person, count + 1);
        response.setContentType("text/html");
        response.getWriter().printf("""
            <html>
                <head>
                    <title>DemoApp</title>
                </head>
                <body>
                    <h1>Hello %s</h1>
                    <b>Number of Greetings: </b>%d
                </body>
            </html>
            """, person, count);
        if(count > 4)
            session.invalidate();
    }
    
    
}
