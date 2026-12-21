package app.components;

import java.io.IOException;
import java.util.Date;
import java.util.Random;

import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServlet;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;

public class GamblingServlet extends HttpServlet {
    
    private static final Random lotto = new Random();

    private final int digits;

    public GamblingServlet(int digits) {
        this.digits = digits;
    }

    @Override
    protected void doGet(HttpServletRequest request, HttpServletResponse response) throws ServletException, IOException {
        var winner = new StringBuilder(digits);
        for(int i = 0; i < digits; ++i)
            winner.append(lotto.nextInt(10));
        response.setContentType("text/html");
        response.getWriter().printf("""
            <html>
                <head>
                    <title>DemoApp</title>
                </head>
                <body>
                    <h1>Welcome Visitor</h1>
                    <b>Jackpot Number: </b>%s
                    <hr/>
                    <span>%s</span>
                </body>
            </html>
            """, winner, new Date());
    }

    

}
