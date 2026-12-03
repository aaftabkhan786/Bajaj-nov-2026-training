console.log(`Advance Math started!`);

export default function advanceMathModuleMessage():string{
    return "I am comming to advance math module";
}

export function square(num:number):number{
    return num *num;
}

export function squareRoot(num:number):number{
    return Math.sqrt(num);
}

console.log(`Advance Math module ended!`);
