package app.services;

import org.springframework.grpc.server.service.GrpcService;

import io.grpc.Status;
import io.grpc.stub.StreamObserver;
import sales.OrderManagerGrpc.OrderManagerImplBase;
import sales.OrderManagerOuterClass.CustomerInput;
import sales.OrderManagerOuterClass.CustomerOrder;
import sales.OrderManagerOuterClass.OrderInput;
import sales.OrderManagerOuterClass.OrderStatus;

@GrpcService
public class OrderManagerOperations extends OrderManagerImplBase {

    private final CustomerModel customerModel;

	public OrderManagerOperations(CustomerModel customerModel) {
        this.customerModel = customerModel;
    }

    @Override
	public void placeOrder(OrderInput request, StreamObserver<OrderStatus> responseObserver) {
        try{
            var entity = customerModel.saveOrder(request.getCustomerCode(), request.getItemCode(), request.getItemCount());
            var message = OrderStatus.newBuilder()
                .setConfirmationCode(entity.getOrderNo())
                .build();
            responseObserver.onNext(message);
            responseObserver.onCompleted();
        }catch(Exception e){
            var fault = Status.INVALID_ARGUMENT.withDescription("Order Failed").asRuntimeException();
            responseObserver.onError(fault);
        }
	}

	@Override
	public void fetchOrders(CustomerInput request, StreamObserver<CustomerOrder> responseObserver) {
        var orders = customerModel.loadOrders(request.getCustomerCode());
        orders.stream()
            .map(entity -> CustomerOrder.newBuilder()
                .setItemCode(entity.getProductNo())
                .setItemCount(entity.getQuantity())
                .setConfirmationDate(entity.orderDateAsString())
                .build()
            )
            .forEach(message -> responseObserver.onNext(message));
        responseObserver.onCompleted();

	}

}
