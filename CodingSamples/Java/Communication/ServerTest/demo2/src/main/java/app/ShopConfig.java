package app;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import app.common.SequentialCounter;
import app.common.SimpleCounter;

@Configuration
public class ShopConfig {
    
    @Bean
    SimpleCounter sequentialCounter() {
        return new SequentialCounter(1000000, 1);
    }
}
