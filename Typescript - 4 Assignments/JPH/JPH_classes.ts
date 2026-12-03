
// abstract class Common {
//     constructor(public readonly id: number) {}
//     get Id(): number {
//         return this.id;
//     }
// }
// class Geo {
//     constructor(public lat: string, public lng: string) {}
// }

// class Address {
//     constructor(
//         public street: string,
//         public suite: string,
//         public city: string,
//         public zipcode: string
//     ) {}
// }

// class Post extends Common {
//     constructor(
//         _id: number,
//         public _title: string,
//         public _body: string,
//         public _user?: User
//     ) {
//         super(_id);
//     }


//     get userId(): number | undefined {
//         return this._user?.id;
//     }


//     set user(value: User) {
//         this._user = value;
//     }

//     getPostInfo(): void {
//         console.log(`Post details :- 
//             postId: ${this.id},
//             title: ${this._title},
//             body: ${this._body},
//             userId: ${this._user?.id}`);
//     }
// }
// ------------------------------------------------------------------------------------------------------
// class Comments extends Common {
//     constructor(
//         _id: number,
//         public _name: string,
//         public _email: string,
//         public _body: string,
//         public _post?: Post
//     ) {
//         super(_id);
//     }

//     get postId(): number | undefined {
//         return this._post?.id;
//     }

//     set post(value: Post) {
//         this._post = value;
//     }

//     getCommentInfo(): void {
        
//         console.log(`Comment details :- 
//             Id: ${this.id},
//             Name: ${this._name},
//             Email: ${this._email},
//             Body: ${this._body},
//             PostId: ${this.postId}`);
//     }
// }
// ------------------------------------------------------------------------------------------------------
// class Todos extends Common {
//     constructor(
//         _id: number,
//         private _title: string,
//         private _completed: boolean = false,
//         private _user?: User
//     ) {
//         super(_id);
//     }

//     get userId(): number | undefined {
//         return this._user?.id;
//     }


//     set user(value: User) {
//         this._user = value;
//     }

//     markAsCompleted(): void {
//         this._completed = true;
//     }

//     getTodoInfo(): void {
//         console.log(`Todo details :- 
//             Id: ${this.id},
//             Title: ${this._title},
//             Completed: ${this._completed},
//             UserId: ${this.userId}`);
//     }
// }

// ------------------------------------------------------------------------------------------------------
class User extends Common{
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

// Generic method to fetch all objects or a single object
async function fetchFromApi<T>(endpoint: string, id?: number): Promise<T> {
    const url = id ? `${endpoint}/${id}` : endpoint;
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error(`Failed to fetch data from ${url}: ${response.statusText}`);
    }
    return response.json();
}

// Example usage
(async () => {
    const endpoint = "https://jsonplaceholder.typicode.com/posts";

    try {
        // Fetch all objects
        const allObjects = await fetchFromApi<Post[]>(endpoint);
        console.log("All Objects:", allObjects);

        // Fetch a single object by userId
        const singleObject = await fetchFromApi<Post>(endpoint, 1);
        console.log("Single object:", singleObject);
    } catch (error) {
        console.error(error);
    }
})();