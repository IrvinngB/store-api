namespace StoreApi.Modules.Catalog;

public sealed class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed record CreateCategoryRequest(string Name, string? Description);

public sealed record UpdateCategoryRequest(string Name, string? Description);

public sealed class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool Featured { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public sealed record CreateProductRequest(
    int CategoryId,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description = null,
    string? ImageUrl = null,
    bool Featured = false);

public sealed record UpdateProductRequest(
    int CategoryId,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description = null,
    string? ImageUrl = null,
    bool Featured = false);

public sealed class ProductReview
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed record CreateReviewRequest(int Rating, string Comment);
