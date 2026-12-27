package app.controllers;

import java.util.ArrayList;
import java.util.List;

import org.springframework.http.HttpStatus;
import org.springframework.http.ProblemDetail;
import org.springframework.http.ResponseEntity;
import org.springframework.security.core.annotation.AuthenticationPrincipal;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import app.controllers.resources.OrderEntry;
import app.controllers.resources.OrderInfo;
import sales.OrderManagerGrpc.OrderManagerBlockingStub;
import sales.OrderManagerOuterClass.CustomerInput;
import sales.OrderManagerOuterClass.OrderInput;

@RestController
@RequestMapping("/api/customer")
public class CustomerController {

    private final OrderManagerBlockingStub proxy;

    public CustomerController(OrderManagerBlockingStub proxy) {
        this.proxy = proxy;
    }

    @GetMapping("/{id}")
    public ResponseEntity<List<OrderInfo>> readOrders(@PathVariable String id) {
        var resources = new ArrayList<OrderInfo>();
        var request = CustomerInput.newBuilder()
            .setCustomerCode(id)
            .build();
        var reply = proxy.fetchOrders(request);
        reply.forEachRemaining(message -> resources.add(new OrderInfo(
            message.getItemCode(),
            message.getItemCount(),
            message.getConfirmationDate()
        )));
        if(resources.isEmpty())
            return ResponseEntity.notFound().build();
        return ResponseEntity.ok(resources);
    }

    @PostMapping
    public ResponseEntity<OrderEntry> createOrder(@RequestBody OrderEntry resource, @AuthenticationPrincipal String partnerId) {
        if(!partnerId.startsWith("SP"))
            return ResponseEntity.status(HttpStatus.UNAUTHORIZED).build();
        var request = OrderInput.newBuilder()
            .setCustomerCode(resource.getCustomerId())
            .setItemCode(resource.getProductNo())
            .setItemCount(resource.getQuantity())
            .build();
        try{
            var reply = proxy.placeOrder(request);
            resource.setOrderNo(reply.getConfirmationCode());
            return ResponseEntity.ok(resource);
        }catch(Exception e){
            var problem = ProblemDetail.forStatusAndDetail(HttpStatus.INTERNAL_SERVER_ERROR, "Order Failed");
            return ResponseEntity.of(problem).build();
        }
    }
}
