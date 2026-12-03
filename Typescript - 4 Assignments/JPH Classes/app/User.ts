import Identity from "./Identity";
import Address from "./Address";
import Geo from "./Geo";
export default class User extends Identity{
    address?: Address;
    geo?: Geo;
    
    constructor(
        _id: number,
        public _name: string,
        public _username: string,
        public _email: string
    ) {
        super(_id);
    }

    get UserId(): number {
        return this.id;
    }

    set userAddress(value: Address) {
        this.address = new Address(value.street, value.suite, value.city, value.zipcode);
        
    }
    set userGeoLocation(value: Geo) {
        this.geo = new Geo(value.lat, value.lng);
    }

    getUserInfo(): void {
        console.log(`User details :-
            Id: ${this.id},
            Name: ${this._name},
            Username: ${this._username},
            Email: ${this._email},
            Address: ${this.address?.street}, ${this.address?.suite}, ${this.address?.city}, ${this.address?.zipcode}`);
    }
}
