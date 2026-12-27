package app.services;

import java.util.Date;
import java.util.List;

import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import app.data.CounterRepository;
import app.data.OrderEntity;
import app.data.OrderRepository;

@Service
public class CustomerModel {
    
    private final OrderRepository orderRepository;

    private final CounterRepository counterRepository;

	public CustomerModel(OrderRepository orderRepository, CounterRepository counterRepository) {
		this.orderRepository = orderRepository;
		this.counterRepository = counterRepository;
	}

    public List<OrderEntity> loadOrders(String customerId) {
        return orderRepository.findByCustomerId(customerId);
    }

    @Transactional
    public OrderEntity saveOrder(String customerId, int productNo, int quantity) {
        var ctr = counterRepository.findById("orders");
        int orderNo = ctr.get().nextValue(1000);
        var order = new OrderEntity();
        order.setOrderNo(orderNo);
        order.setOrderDate(new Date());
        order.setCustomerId(customerId);
        order.setProductNo(productNo);
        order.setQuantity(quantity);
        orderRepository.saveAndFlush(order);
        return order;
    }
}
