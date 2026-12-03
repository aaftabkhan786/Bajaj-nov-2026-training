"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var calculate;
(function (calculate) {
    let externalSales;
    (function (externalSales) {
        function salesNetProfit(cogs, expanses, actualSales, gst) {
            let gstAmount = actualSales * (gst / 100);
            let profit = actualSales - (cogs + expanses + gstAmount);
            return `Sales Net profit for external sales is ${'\u20B9'} ${profit}`;
        }
        externalSales.salesNetProfit = salesNetProfit;
    })(externalSales = calculate.externalSales || (calculate.externalSales = {}));
    let intenalsales;
    (function (intenalsales) {
        function salesNetProfit(cogs, expanses, actualSales) {
            let profit = actualSales - (cogs + expanses);
            return `Sales Net profit for internal sales is ${'\u20B9'} ${profit}`;
        }
        intenalsales.salesNetProfit = salesNetProfit;
    })(intenalsales = calculate.intenalsales || (calculate.intenalsales = {}));
})(calculate || (calculate = {}));
console.log(calculate.externalSales.salesNetProfit(1000, 500, 2000, 18));
console.log(calculate.intenalsales.salesNetProfit(1000, 500, 2000));
//# sourceMappingURL=salesNetProfit.js.map