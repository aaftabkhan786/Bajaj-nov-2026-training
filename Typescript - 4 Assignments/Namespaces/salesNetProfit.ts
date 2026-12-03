namespace calculate{
    export namespace externalSales{
        export function salesNetProfit(cogs:number,expanses:number ,actualSales:number, gst:number) : string
        {
            let gstAmount = actualSales * (gst/100);
            let profit = actualSales-(cogs+expanses+gstAmount);
            return `Sales Net profit for external sales is ${'\u20B9'} ${profit}`;
        }
    }
    export namespace intenalsales{
        export function salesNetProfit(cogs:number,expanses:number ,actualSales:number) : string
        {
            let profit = actualSales-(cogs+expanses);
            return `Sales Net profit for internal sales is ${'\u20B9'} ${profit}`;
        }
    }
}
console.log(calculate.externalSales.salesNetProfit(1000,500,2000,18));
console.log(calculate.intenalsales.salesNetProfit(1000,500,2000));