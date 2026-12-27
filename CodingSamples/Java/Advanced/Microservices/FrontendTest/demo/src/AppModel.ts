//const restUri = "http://localhost:5000/api";
const restUri = "/api";

export type OrderInfo = {
    productNo: number;
    quantity: number;
    orderDate: string;
};

export const AppModel = {

    token: "",

    async receiveOtp(uid: string): Promise<void> {
        await fetch(`${restUri}/partner/${uid}`);
    },

    async receiveToken(uid: string, otp: string): Promise<boolean> {
        const request: RequestInit = {
            method: "post",
            headers: {"Content-Type": "application/json"},
            body: JSON.stringify({
                partnerId: uid,
                passcode: otp
            })
        };
        const response = await fetch(`${restUri}/partner`, request);
        if(response.ok){
            this.token = await response.text();
            return true;
        }
        return false;
    },

    async loadOrders(customerId: string): Promise<OrderInfo[]>{
        const request: RequestInit = {
            method: "get",
            headers: {"Authorization": "Bearer " + this.token} 
        };
        const response = await fetch(`${restUri}/customer/${customerId}`, request);
        if(response.ok)
            return await response.json();
        return [];
    },

    async saveOrder(customerId: string, productNo: number, quantity: number): Promise<number> {
        const request: RequestInit = {
            method: "post",
            headers: {
                "Authorization": "Bearer " + this.token,
                "Content-Type": "application/json"
            },
            body: JSON.stringify({customerId, productNo, quantity})
        };
        const response = await fetch(`${restUri}/customer`, request);
        if(response.ok){
            const entry = await response.json();
            return entry.orderNo;
        }
        return 0;
    }
};