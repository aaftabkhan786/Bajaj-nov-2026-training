export default async function fetchFromApi<T>(
    endpoint: string,
    id?: number
): Promise<T> {

    const url = id !== undefined
        ? `${endpoint}/${id}`
        : endpoint;

    const response = await fetch(url);

    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }

    return response.json();
}