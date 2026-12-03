namespace Payment {
    export namespace COD {
        function makePayment(orderId:number, customerId:number, amount:number) : string
        {
            return `Customer Id : ${customerId} has paid the cash amount of INR ${amount} 
            for an order id ${orderId} !`;
        }
    }
    export namespace wallet {
        function makePayment(orderId:number, customerId:number, amount:number, walleName:string): string
        {
            return `Customer Id : ${customerId} has paid the cash amount of INR ${amount} 
            for an order id ${orderId} !`;
        }
    }
}
// console.log(Payment.COD.);
