import Identity from "./Identity";
import User from "./User";

export default class Todos extends Identity {
    constructor(
        _id: number,
        private _title: string,
        private _completed: boolean = false,
        private _user?: User
    ) {
        super(_id);
    }

    get userId(): number | undefined {
        return this._user?.id;
    }


    set user(value: User) {
        this._user = value;
    }

    markAsCompleted(): void {
        this._completed = true;
    }

    getTodoInfo(): void {
        console.log(`Todo details :- 
            Id: ${this.id},
            Title: ${this._title},
            Completed: ${this._completed},
            UserId: ${this.userId}`);
    }
}
