"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Generics_1 = __importDefault(require("./app/Generics"));
async function main() {
    const endpoint = "https://jsonplaceholder.typicode.com/todos";
    // Fetch all records
    const allObjects = await (0, Generics_1.default)(endpoint);
    console.log("All Objects:", allObjects);
    // Fetch single record
    const singleObject = await (0, Generics_1.default)(endpoint, 1);
    console.log("Single Object:", singleObject);
}
main().catch(console.error);
//# sourceMappingURL=main.js.map