package app.components;

import java.io.IOException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

import jakarta.servlet.jsp.JspException;
import jakarta.servlet.jsp.tagext.SimpleTagSupport;

public class ClockTag extends SimpleTagSupport {
    
    private String format = "yyyy-MM-dd HH:mm:ss";

    public void setFormat(String format) {
        this.format = format;
    }

    @Override
    public void doTag() throws JspException, IOException {
        var context = super.getJspContext();
        String time = LocalDateTime.now()
            .format(DateTimeFormatter.ofPattern(format));
        context.getOut().write(time);
    }

}
