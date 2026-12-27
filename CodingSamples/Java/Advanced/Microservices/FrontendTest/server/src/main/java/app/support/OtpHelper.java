package app.support;

import java.security.SecureRandom;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

import org.springframework.mail.SimpleMailMessage;
import org.springframework.mail.javamail.JavaMailSenderImpl;
import org.springframework.stereotype.Component;

@Component
public class OtpHelper {
    
    private final String suffix = "@sales.met.edu";

    private final Map<String, Integer> passcodes = Collections.synchronizedMap(new HashMap<>());

    public void mailPasscode(String receiver) {
        Integer digits = new SecureRandom().nextInt(100000, 1000000);
        var transport = new JavaMailSenderImpl();
        transport.setHost("localhost");
        transport.setPort(2525);
        var message = new SimpleMailMessage();
        message.setFrom("app" + suffix);
        message.setTo(receiver + suffix);
        message.setSubject("OTP");
        message.setText(digits.toString());
        transport.send(message);
        passcodes.put(receiver, digits);
    }

    public boolean verifyPasscode(String receiver, int digits) {
        Integer value = passcodes.remove(receiver);
        return value != null && value.equals(digits);
    }
}
