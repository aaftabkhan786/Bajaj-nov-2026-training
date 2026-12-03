"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Identity_1 = __importDefault(require("./Identity"));
class Post extends Identity_1.default {
    _title;
    _body;
    _user;
    constructor(_id, _title, _body, _user) {
        super(_id);
        this._title = _title;
        this._body = _body;
        this._user = _user;
    }
    get userId() {
        return this._user?.id;
    }
    set user(value) {
        this._user = value;
    }
    getPostInfo() {
        console.log(`Post details :- 
            postId: ${this.id},
            title: ${this._title},
            body: ${this._body},
            userId: ${this._user?.id}`);
    }
}
exports.default = Post;
//# sourceMappingURL=Post.js.map