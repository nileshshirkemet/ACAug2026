package app.components;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;

import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;

@WebServlet("/Greet/*")
public class GreetingServlet extends HttpServlet {

    @Override
    protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
        String pi = request.getPathInfo();
        String person = pi != null ? pi.substring(1) : "Friend";
        var app = super.getServletContext();
        Integer count;
        synchronized(app){
            count = (Integer)app.getAttribute(person);
            if(count == null)
                count = 1;
            app.setAttribute(person, count + 1);
        }
        String page = request.getHeader("User-Agent").contains("Mobile")
            ? app.getRealPath("/WEB-INF/templates/hello.html")
            : app.getRealPath("/WEB-INF/templates/welcome.html");
        String content = Files.readString(Path.of(page))
            .replace("|visitor.name|", person)
            .replace("|greet.count|", count.toString());
        response.setContentType("text/html");
        response.getWriter().write(content);
    }

    
}
