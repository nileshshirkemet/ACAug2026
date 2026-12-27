package app.support;

import java.security.SecureRandom;
import java.time.Instant;

import org.springframework.stereotype.Component;

import com.auth0.jwt.JWT;
import com.auth0.jwt.algorithms.Algorithm;

@Component
public class JwtHelper {
    
    private final String domain = "sales.met.edu";

    private final Algorithm signer;

    public JwtHelper() {
        byte[] secret = new byte[32];
        new SecureRandom().nextBytes(secret);
        signer = Algorithm.HMAC256(secret);
    }

    public String createToken(String user) {
        return JWT.create()
            .withSubject(user)
            .withIssuer(domain)
            .withAudience(domain)
            .withExpiresAt(Instant.now().plusSeconds(20 * 60))
            .sign(signer);
    }

    public String validateToken(String token) {
        return JWT.require(signer)
            .withIssuer(domain)
            .withAudience(domain)
            .build()
            .verify(token)
            .getSubject();
    }
}
