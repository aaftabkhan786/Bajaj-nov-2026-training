import Identity from "./Identity";
import Post from "./Post";

export default class Comments extends Identity {
    constructor(
        _id: number,
        public _name: string,
        public _email: string,
        public _body: string,
        public _post?: Post
    ) {
        super(_id);
    }

    get postId(): number | undefined {
        return this._post?.id;
    }

    set post(value: Post) {
        this._post = value;
    }

    getCommentInfo(): void {
        
        console.log(`Comment details :- 
            Id: ${this.id},
            Name: ${this._name},
            Email: ${this._email},
            Body: ${this._body},
            PostId: ${this.postId}`);
    }
}