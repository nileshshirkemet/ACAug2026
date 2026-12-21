package app.components;

import java.io.IOException;

import com.fasterxml.jackson.databind.json.JsonMapper;

import jakarta.servlet.ServletException;
import jakarta.servlet.annotation.WebServlet;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import tourism.SiteManager;
import tourism.Visitor;

@WebServlet("/api/feedbacks")
public class SiteServlet extends HttpServlet {
    
    private final SiteManager model = new SiteManager();

    private final JsonMapper mapper = JsonMapper.builder()
        .addMixIn(Visitor.class, VisitorMixin.class)
        .build();

    @Override
    protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
        var visitors = model.getVisitors();
        response.setContentType("application/json");
        mapper.writeValue(response.getWriter(), visitors);
    }

    @Override
    protected void doPut(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
        Feedback input = mapper.readValue(request.getReader(), Feedback.class);
        if(!model.registerVisit(input.person, input.ranking))
            response.sendError(400);
    }

    
    
}
