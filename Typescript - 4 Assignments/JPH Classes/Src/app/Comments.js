"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Identity_1 = __importDefault(require("./Identity"));
class Comments extends Identity_1.default {
    _name;
    _email;
    _body;
    _post;
    constructor(_id, _name, _email, _body, _post) {
        super(_id);
        this._name = _name;
        this._email = _email;
        this._body = _body;
        this._post = _post;
    }
    get postId() {
        return this._post?.id;
    }
    set post(value) {
        this._post = value;
    }
    getCommentInfo() {
        console.log(`Comment details :- 
            Id: ${this.id},
            Name: ${this._name},
            Email: ${this._email},
            Body: ${this._body},
            PostId: ${this.postId}`);
    }
}
exports.default = Comments;
//# sourceMappingURL=Comments.js.map