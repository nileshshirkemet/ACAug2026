import React from 'react'
import './App.css'
import { AppModel, type OrderInfo } from './AppModel';
import { OrderViewer } from './OrderViewer';

function App() {

  const [uid, setUid] = React.useState("");
  const [otp, setOtp] = React.useState("");
  const [customerId, setCustomerId] = React.useState("");
  const [productNo, setProductNo] = React.useState("");
  const [quantity, setQuantity] = React.useState("");
  const [statusReport, setStatusReport] = React.useState("Ready");
  const [signedIn, setSignedIn] = React.useState(false);
  const [orders, setOrders] = React.useState<OrderInfo[]>([]);

  const handleGetOtp = async () => {
    await AppModel.receiveOtp(uid);
    setStatusReport("OTP sent");
  };

  const handleSignIn = async () => {
    const result = await AppModel.receiveToken(uid, otp);
    setSignedIn(result);
    setStatusReport(result ? "Ready" : "Login failed");
  };

  const handleLookup = async () => {
    const result = await AppModel.loadOrders(customerId);
    setStatusReport(`Found ${result.length} orders`);
    setOrders(result);
  };

  const handleOrder = async () => {
    const result = await AppModel.saveOrder(customerId, Number(productNo), Number(quantity));
    setStatusReport(result ? `New order number is ${result}` : "Order failed");
    setOrders([]);
  };

  return (
    <>
        <h1>Welcome Sales Partner</h1>
        <hr/>
        <table>
            <tbody>
                <tr>
                    <td colSpan={2}>
                        <h2>Please Login</h2>
                    </td>
                </tr>
                <tr>
                    <td>
                        <b>UID: </b>
                    </td>
                    <td>
                        <input type="text" value={uid} onChange={e => setUid(e.target.value)}/>
                    </td>
                    <td>
                        <button onClick={handleGetOtp}>Get OTP</button>
                    </td>
                </tr>
                <tr>
                    <td>
                        <b>OTP: </b>
                    </td>
                    <td>
                        <input type="password" value={otp} onChange={e => setOtp(e.target.value)}/>
                    </td>
                    <td>
                        <button onClick={handleSignIn}>Sign In</button>
                    </td>
                </tr>
            </tbody>
        </table>
        <hr/>
        <table>
            <tbody>
                <tr>
                    <td colSpan={2}>
                        <h2>Manage Orders</h2>
                    </td>
                </tr>
                <tr>
                    <td>
                        <b>Customer ID: </b>
                    </td>
                    <td>
                        <input type="text" value={customerId} onChange={e => setCustomerId(e.target.value)}/>
                    </td>
                    <td>
                        <button disabled={!signedIn} onClick={handleLookup}>Lookup</button>
                    </td>
                </tr>
                <tr>
                    <td>
                        <b>Product No: </b>
                    </td>
                    <td>
                        <input type="text" value={productNo} onChange={e => setProductNo(e.target.value)}/>
                    </td>                    
                </tr>
                <tr>
                    <td>
                        <b>Quantity: </b>
                    </td>
                    <td>
                        <input type="text" value={quantity} onChange={e => setQuantity(e.target.value)}/>
                    </td>
                    <td>
                        <button disabled={!signedIn} onClick={handleOrder}>Order</button>
                    </td>
                </tr>
            </tbody>
        </table>
        <hr/>
        <h3>{statusReport}</h3>
        <OrderViewer entries={orders} />
    </>
  )
}

export default App
