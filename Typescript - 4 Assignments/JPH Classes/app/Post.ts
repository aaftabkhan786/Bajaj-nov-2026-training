import Identity from "./Identity";
import User  from "./User";

export default class Post extends Identity {
    constructor(
        _id: number,
        public _title: string,
        public _body: string,
        public _user?: User
    ) {
        super(_id);
    }


    get userId(): number | undefined {
        return this._user?.id;
    }


    set user(value: User) {
        this._user = value;
    }

    getPostInfo(): void {
        console.log(`Post details :- 
            postId: ${this.id},
            title: ${this._title},
            body: ${this._body},
            userId: ${this._user?.id}`);
    }
}