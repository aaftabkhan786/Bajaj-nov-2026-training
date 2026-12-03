"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Identity_1 = __importDefault(require("./Identity"));
const Address_1 = __importDefault(require("./Address"));
const Geo_1 = __importDefault(require("./Geo"));
class User extends Identity_1.default {
    _name;
    _username;
    _email;
    address;
    geo;
    constructor(_id, _name, _username, _email) {
        super(_id);
        this._name = _name;
        this._username = _username;
        this._email = _email;
    }
    get UserId() {
        return this.id;
    }
    set userAddress(value) {
        this.address = new Address_1.default(value.street, value.suite, value.city, value.zipcode);
    }
    set userGeoLocation(value) {
        this.geo = new Geo_1.default(value.lat, value.lng);
    }
    getUserInfo() {
        console.log(`User details :-
            Id: ${this.id},
            Name: ${this._name},
            Username: ${this._username},
            Email: ${this._email},
            Address: ${this.address?.street}, ${this.address?.suite}, ${this.address?.city}, ${this.address?.zipcode}`);
    }
}
exports.default = User;
//# sourceMappingURL=User.js.map