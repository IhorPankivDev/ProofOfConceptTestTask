import * as signalR from "@microsoft/signalr";

const BASE_URL = "https://localhost:7151";

export default function connectToHub() {
    return new signalR.HubConnectionBuilder()
        .withUrl(`${BASE_URL}/hubs/sensors`, { withCredentials: true })
        .withAutomaticReconnect()
        .build();
}