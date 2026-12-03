console.log("Person started!");

export default class person {
    constructor(public firstName:string, public lastName:string, public city:string){
        console.log(`person class constructor executed`);
    }
    getPersonInfo(){
        return `person ${this.firstName} ${this.lastName} lives in city ${this.city}`;
    }
}

console.log("Person ended!");