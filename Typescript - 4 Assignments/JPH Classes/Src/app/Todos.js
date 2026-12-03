"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Identity_1 = __importDefault(require("./Identity"));
class Todos extends Identity_1.default {
    _title;
    _completed;
    _user;
    constructor(_id, _title, _completed = false, _user) {
        super(_id);
        this._title = _title;
        this._completed = _completed;
        this._user = _user;
    }
    get userId() {
        return this._user?.id;
    }
    set user(value) {
        this._user = value;
    }
    markAsCompleted() {
        this._completed = true;
    }
    getTodoInfo() {
        console.log(`Todo details :- 
            Id: ${this.id},
            Title: ${this._title},
            Completed: ${this._completed},
            UserId: ${this.userId}`);
    }
}
exports.default = Todos;
//# sourceMappingURL=Todos.js.map