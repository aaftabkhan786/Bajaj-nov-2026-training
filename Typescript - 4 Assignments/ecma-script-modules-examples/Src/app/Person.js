"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
console.log("Person started!");
class person {
    firstName;
    lastName;
    city;
    constructor(firstName, lastName, city) {
        this.firstName = firstName;
        this.lastName = lastName;
        this.city = city;
        console.log(`person class constructor executed`);
    }
    getPersonInfo() {
        return `person ${this.firstName} ${this.lastName} lives in city ${this.city}`;
    }
}
exports.default = person;
console.log("Person ended!");
//# sourceMappingURL=Person.js.map