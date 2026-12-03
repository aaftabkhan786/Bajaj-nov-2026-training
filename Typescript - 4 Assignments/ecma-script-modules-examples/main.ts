console.log("Main module started!");

import basicMathMessage,{addition, substraction, multiplication, division} from "./app/BasicMath";
import Customer from "./app/Customer";
console.log(basicMathMessage());
console.log(`Addition - ${addition(100,200)}`);
console.log(`Substraction - ${substraction(100,200)}`);
console.log(`Multiplication - ${multiplication(100,200)}`);
console.log(`Division - ${division(100,200)}`);

const c1 = new Customer("Pravinkumar", "R.D", "Pune");
console.log(c1.getPersonInfo());
const c2 = new Customer("Aaftab", "khan", "blr");
console.log(c2.getPersonInfo());

console.log("Main module ended!");