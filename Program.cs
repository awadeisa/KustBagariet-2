using Azure.Data.Tables;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var connectionString =
    builder.Configuration.GetConnectionString("StorageConnection")
    ?? throw new InvalidOperationException(
        "StorageConnection saknas i appsettings.json");

var customersTable =
    new TableClient(connectionString, "Customers");

var ordersTable =
    new TableClient(connectionString, "Orders");

customersTable.CreateIfNotExists();

await customersTable.UpsertEntityAsync(
    new TableEntity("Customer", "1")
    {
        ["Name"] = "Robi Komo",
        ["Email"] = "komo@moon.com"
    });


ordersTable.CreateIfNotExists();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   // app.UseSwagger();
   // app.UseSwaggerUI();
}

// Hämta alla kunder
app.MapGet("/api/customers", async () =>
{
    var customers = new List<object>();

    await foreach (var entity in customersTable.QueryAsync<TableEntity>())
    {
        customers.Add(new
        {
            Id = entity.RowKey,
            Name = entity.ContainsKey("Name")
                ? entity["Name"]
                : "",
            Email = entity.ContainsKey("Email")
                ? entity["Email"]
                : ""
        });
    }

    return Results.Ok(customers);
});

// Hämta alla ordrar
app.MapGet("/api/orders", async () =>
{
    var orders = new List<object>();

    await foreach (var entity in ordersTable.QueryAsync<TableEntity>())
    {
        orders.Add(new
        {
            Id = entity.RowKey,
            CustomerName = entity.ContainsKey("CustomerName")
                ? entity["CustomerName"]
                : "",
            Product = entity.ContainsKey("Product")
                ? entity["Product"]
                : "",
            Quantity = entity.ContainsKey("Quantity")
                ? entity["Quantity"]
                : 0
        });
    }

    return Results.Ok(orders);
});

// Skapa order
app.MapPost("/api/orders", async (OrderRequest request) =>
{
    if (request.Quantity <= 0)
    {
        return Results.BadRequest(new
        {
            Error = "Quantity måste vara större än noll"
        });
    }

    var entity = new TableEntity(
        "Orders",
        Guid.NewGuid().ToString())
    {
        ["CustomerName"] = request.CustomerName,
        ["Product"] = request.Product,
        ["Quantity"] = request.Quantity,
        ["Created"] = DateTime.UtcNow
    };

    await ordersTable.AddEntityAsync(entity);

 

    return Results.Created(
        "/api/orders",
        new { Status = "Created" });
});



    await ordersTable.UpsertEntityAsync(
    new TableEntity("Orders", "1")
    {
        ["CustomerName"] = "Robin komo",
        ["Product"] = "PrincessTårta",
        ["Quantity"] = 1
    });
    

app.Run();

public record OrderRequest(
    string CustomerName,
    string Product,
    int Quantity
);