"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
console.log("Customer started!");
const Person_1 = __importDefault(require("./Person"));
class Customer extends Person_1.default {
    constructor(fname, lname, city) {
        super(fname, lname, city);
        console.log(`Customer class constructor executed`);
    }
}
exports.default = Customer;
// export default new Customer("no Name", "no Name", "no Name");
console.log("Customer ended!");
//# sourceMappingURL=Customer.js.map