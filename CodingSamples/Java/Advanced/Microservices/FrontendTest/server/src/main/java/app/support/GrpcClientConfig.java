package app.support;

import org.springframework.beans.factory.DisposableBean;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import io.grpc.ManagedChannel;
import io.grpc.ManagedChannelBuilder;
import sales.OrderManagerGrpc;
import sales.OrderManagerGrpc.OrderManagerBlockingStub;

@Configuration
public class GrpcClientConfig implements DisposableBean {
    
    private final ManagedChannel channel = ManagedChannelBuilder
        .forAddress("localhost", 4040)
        .usePlaintext()
        .build();

    @Bean
    OrderManagerBlockingStub orderManagerBlockingStub(){
        return OrderManagerGrpc.newBlockingStub(channel);
    }

    @Override
    public void destroy() throws Exception {
        channel.shutdown();
    }

        
}
