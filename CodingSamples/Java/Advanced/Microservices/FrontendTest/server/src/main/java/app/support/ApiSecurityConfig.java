package app.support;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity;
import org.springframework.security.web.SecurityFilterChain;
import org.springframework.security.web.context.SecurityContextHolderFilter;

@Configuration
@EnableWebSecurity
public class ApiSecurityConfig {
    
    
    @Bean
    SecurityFilterChain securityFilterChain(HttpSecurity http, JwtHelper jwtHelper) {
        return http.csrf(c -> c.disable())
            .addFilterAfter(new ApiAuthenticationFilter(jwtHelper), SecurityContextHolderFilter.class)
            .authorizeHttpRequests(auth -> auth
                .requestMatchers("/api/partner/**")
                .permitAll()
                .anyRequest()
                .authenticated()
            )
            .build();
    }
}
