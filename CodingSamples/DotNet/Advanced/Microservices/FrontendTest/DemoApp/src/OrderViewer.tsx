import type { OrderInfo } from "./AppModel";

type Invoice = {
    entries: OrderInfo[];
};

export function OrderViewer({entries}: Invoice) {
    return (entries.length > 0 &&
        <table border={1}>
            <thead>
                <tr>
                    <th>Product No</th>
                    <th>Quantity</th>
                    <th>Order Date</th>
                </tr>
            </thead>
            <tbody>
                {entries.map((entry, index) => (
                    <tr key={index}>
                        <td>{entry.productNo}</td>
                        <td>{entry.quantity}</td>
                        <td>{entry.orderDate}</td>
                    </tr>
                ))}
            </tbody>
        </table>
    );
}