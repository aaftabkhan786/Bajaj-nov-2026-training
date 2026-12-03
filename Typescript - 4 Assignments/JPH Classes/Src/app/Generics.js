"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.default = fetchFromApi;
async function fetchFromApi(endpoint, id) {
    const url = id !== undefined
        ? `${endpoint}/${id}`
        : endpoint;
    const response = await fetch(url);
    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }
    return response.json();
}
//# sourceMappingURL=Generics.js.map