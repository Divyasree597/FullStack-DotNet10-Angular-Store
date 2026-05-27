using Microsoft.EntityFrameworkCore;
using ResumeProject.Api;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Enable CORS for Angular Frontend (Typically runs on port 4200)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure Serilog Logger
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("EcommerceDb"));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");

// GET all products
app.MapGet("/products", async (AppDbContext db) =>
    await db.Products.ToListAsync());

// POST a new product
app.MapPost("/products", async (Product product, AppDbContext db) =>
{
    db.Products.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
});

// POST: Submit a new order with validation and logging
app.MapPost("/orders", async (Order order, AppDbContext db, ILogger<Program> logger) =>
{
    if (order.Quantity <= 0)
    {
        logger.LogWarning("Validation failed: Order attempted with negative quantity: {Qty}", order.Quantity);
        return Results.BadRequest("Quantity must be greater than zero.");
    }

    var product = await db.Products.FindAsync(order.ProductId);
    if (product == null) return Results.NotFound("Product not found.");

    if (product.Stock < order.Quantity)
    {
        logger.LogWarning("Inventory shortage for Product ID {Id}. Requested: {Req}, Available: {Avail}",
            product.Id, order.Quantity, product.Stock);
        return Results.BadRequest($"Not enough stock. Only {product.Stock} items left.");
    }

    product.Stock -= order.Quantity;
    db.Orders.Add(order);
    await db.SaveChangesAsync();

    logger.LogInformation("Successfully processed order for Product ID {Id}. Remaining stock: {Stock}",
        product.Id, product.Stock);

    return Results.Created($"/orders/{order.Id}", order);
});

// Seed initial data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Laptop", Price = 70000m, Stock = 10 },
            new Product { Name = "Mouse", Price = 1000m, Stock = 50 },
            new Product { Name = "Wireless-Charger", Price = 15000m, Stock = 10 },
            new Product { Name = "Headset", Price = 10000m, Stock = 15 }
        );
        db.SaveChanges();
    }
}

app.Run();
