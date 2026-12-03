console.log(`Basic Math started!`);
import {square} from "./advanceMath"
import advanceMathModuleMessage from "./advanceMath";

export default function basicMathModuleMessage():string{
    return "I am comming to basic math module";
}

function addition(num1:number, num2:number):number 
{
    return num1+num2;
}

function substraction(num1:number, num2:number):number 
{
    return num1-num2;
}

function multiplication(num1:number, num2:number):number 
{
    return num1*num2;
}

function division(num1:number, num2:number):number 
{
    return num1/num2;
}
console.log(advanceMathModuleMessage());
console.log(square(5));

export{addition,substraction,multiplication,division}
console.log(`Basic Math module ended!`);