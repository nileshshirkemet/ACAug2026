package app;

import org.springframework.context.annotation.AnnotationConfigApplicationContext;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.PropertySource;

import app.layers.communication.ShopWorker;

@ComponentScan
@PropertySource("classpath:application.properties")
public class Program {
    
    public static void main(String[] args) throws Exception {
        try(var container = new AnnotationConfigApplicationContext(Program.class)){
            container.getBean(ShopWorker.class).run();
        }
    }

}

