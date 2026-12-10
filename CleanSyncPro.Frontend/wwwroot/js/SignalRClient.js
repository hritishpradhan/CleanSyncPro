const connection = new signalR.HubConnectionBuilder()
    .withUrl("/bookingHub")
    .configureLogging(signalR.LogLevel.Information)
    .build();

connection.on("ReceiveUpdate", (data) => {
    console.log("Received update:", data);
    // Optionally update UI components
});

connection.start().catch(err => console.error(err.toString()));
