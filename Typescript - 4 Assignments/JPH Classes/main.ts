import fetchFromApi from "./app/Generics";

async function main(): Promise<void> {

    const endpoint = "https://jsonplaceholder.typicode.com/todos";

    // Fetch all records
    const allObjects = await fetchFromApi<unknown[]>(endpoint);
    console.log("All Objects:", allObjects);

    // Fetch single record
    const singleObject = await fetchFromApi<unknown>(endpoint, 1);
    console.log("Single Object:", singleObject);
}

main().catch(console.error);