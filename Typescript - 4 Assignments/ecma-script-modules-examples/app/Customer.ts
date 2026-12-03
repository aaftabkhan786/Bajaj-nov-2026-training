console.log("Customer started!");

import bajajPerson from "./Person";

export default class Customer extends bajajPerson {
    constructor(fname:string, lname:string, city:string){
        super(fname,lname,city);
        console.log(`Customer class constructor executed`);
    }
}
// export default new Customer("no Name", "no Name", "no Name");

console.log("Customer ended!");