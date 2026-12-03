"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.default = basicMathModuleMessage;
exports.addition = addition;
exports.substraction = substraction;
exports.multiplication = multiplication;
exports.division = division;
console.log(`Basic Math started!`);
const advanceMath_1 = require("./advanceMath");
const advanceMath_2 = __importDefault(require("./advanceMath"));
function basicMathModuleMessage() {
    return "I am comming to basic math module";
}
function addition(num1, num2) {
    return num1 + num2;
}
function substraction(num1, num2) {
    return num1 - num2;
}
function multiplication(num1, num2) {
    return num1 * num2;
}
function division(num1, num2) {
    return num1 / num2;
}
console.log((0, advanceMath_2.default)());
console.log((0, advanceMath_1.square)(5));
console.log(`Basic Math module ended!`);
//# sourceMappingURL=BasicMath.js.map