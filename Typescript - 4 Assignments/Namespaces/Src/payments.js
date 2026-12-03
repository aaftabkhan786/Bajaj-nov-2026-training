"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var Payment;
(function (Payment) {
    let COD;
    (function (COD) {
        function makePayment(orderId, customerId, amount) {
            return `Customer Id : ${customerId} has paid the cash amount of INR ${amount} 
            for an order id ${orderId} !`;
        }
    })(COD = Payment.COD || (Payment.COD = {}));
    let wallet;
    (function (wallet) {
        function makePayment(orderId, customerId, amount, walleName) {
            return `Customer Id : ${customerId} has paid the cash amount of INR ${amount} 
            for an order id ${orderId} !`;
        }
    })(wallet = Payment.wallet || (Payment.wallet = {}));
})(Payment || (Payment = {}));
// console.log(Payment.COD.);
//# sourceMappingURL=payments.js.map