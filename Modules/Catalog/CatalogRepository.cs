using Dapper;
using MySqlConnector;
using StoreApi.Shared.Database;

namespace StoreApi.Modules.Catalog;

public sealed class CatalogRepository(DbConnectionFactory db)
{
    public const string ProductSelectSql = """
        SELECT p.id AS Id,
               p.category_id AS CategoryId,
               c.name AS CategoryName,
               p.name AS Name,
               p.sku AS Sku,
               p.description AS Description,
               p.image_url AS ImageUrl,
               p.featured AS Featured,
               p.price AS Price,
               p.stock AS Stock,
               COALESCE(rv.avg_rating, 0) AS AverageRating,
               COALESCE(rv.review_count, 0) AS ReviewCount,
               p.created_at_utc AS CreatedAtUtc,
               p.updated_at_utc AS UpdatedAtUtc
        FROM products p
        INNER JOIN categories c ON c.id = p.category_id
        LEFT JOIN (
            SELECT product_id,
                   ROUND(AVG(rating), 2) AS avg_rating,
                   COUNT(*) AS review_count
            FROM product_reviews
            GROUP BY product_id
        ) rv ON rv.product_id = p.id
        """;

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync()
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT id AS Id, name AS Name, description AS Description, created_at_utc AS CreatedAtUtc
            FROM categories
            ORDER BY id;
            """;
        var rows = await conn.QueryAsync<Category>(sql);
        return rows.ToList();
    }

    public async Task<Category?> GetCategoryAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT id AS Id, name AS Name, description AS Description, created_at_utc AS CreatedAtUtc
            FROM categories
            WHERE id = @Id;
            """;
        return await conn.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
    }

    public async Task<(Category? Category, string? Error)> CreateCategoryAsync(CreateCategoryRequest request)
    {
        await using var conn = db.CreateConnection();
        try
        {
            const string sql = """
                INSERT INTO categories (name, description)
                VALUES (@Name, @Description);
                SELECT LAST_INSERT_ID();
                """;
            var id = await conn.ExecuteScalarAsync<int>(sql, new
            {
                Name = request.Name.Trim(),
                Description = NullIfWhiteSpace(request.Description)
            });
            return (await GetCategoryAsync(id), null);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return (null, $"Category '{request.Name.Trim()}' already exists.");
        }
    }

    public async Task<(Category? Category, bool NotFound, string? Error)> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        await using var conn = db.CreateConnection();
        try
        {
            const string sql = """
                UPDATE categories
                SET name = @Name, description = @Description
                WHERE id = @Id;
                """;
            var affected = await conn.ExecuteAsync(sql, new
            {
                Id = id,
                Name = request.Name.Trim(),
                Description = NullIfWhiteSpace(request.Description)
            });
            if (affected == 0)
            {
                return (null, true, null);
            }

            return (await GetCategoryAsync(id), false, null);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return (null, false, $"Category '{request.Name.Trim()}' already exists.");
        }
    }

    public async Task<(bool Deleted, string? Error)> DeleteCategoryAsync(int id)
    {
        await using var conn = db.CreateConnection();
        try
        {
            var affected = await conn.ExecuteAsync("DELETE FROM categories WHERE id = @Id;", new { Id = id });
            return (affected > 0, null);
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return (false, "Cannot delete category because it has associated products.");
        }
    }

    public async Task<IReadOnlyList<Product>> GetProductsAsync(
        int? categoryId = null,
        string? search = null,
        bool? featured = null)
    {
        await using var conn = db.CreateConnection();
        var sql = ProductSelectSql + " WHERE 1 = 1";

        var parameters = new DynamicParameters();
        if (categoryId.HasValue)
        {
            sql += " AND p.category_id = @CategoryId";
            parameters.Add("CategoryId", categoryId.Value);
        }

        if (featured.HasValue)
        {
            sql += " AND p.featured = @Featured";
            parameters.Add("Featured", featured.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (p.name LIKE @Search OR p.sku LIKE @Search OR p.description LIKE @Search)";
            parameters.Add("Search", $"%{search.Trim()}%");
        }

        sql += " ORDER BY p.featured DESC, p.id;";
        var rows = await conn.QueryAsync<Product>(sql, parameters);
        return rows.ToList();
    }

    public async Task<Product?> GetProductAsync(int id)
    {
        await using var conn = db.CreateConnection();
        const string sql = ProductSelectSql + " WHERE p.id = @Id;";
        return await conn.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<(Product? Product, string? Error)> CreateProductAsync(CreateProductRequest request)
    {
        await using var conn = db.CreateConnection();
        try
        {
            const string sql = """
                INSERT INTO products (category_id, name, sku, description, image_url, featured, price, stock)
                VALUES (@CategoryId, @Name, @Sku, @Description, @ImageUrl, @Featured, @Price, @Stock);
                SELECT LAST_INSERT_ID();
                """;
            var id = await conn.ExecuteScalarAsync<int>(sql, new
            {
                request.CategoryId,
                Name = request.Name.Trim(),
                Sku = request.Sku.Trim().ToUpperInvariant(),
                Description = NullIfWhiteSpace(request.Description),
                ImageUrl = NullIfWhiteSpace(request.ImageUrl),
                request.Featured,
                request.Price,
                request.Stock
            });
            return (await GetProductAsync(id), null);
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return (null, $"Category {request.CategoryId} does not exist.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return (null, $"SKU '{request.Sku.Trim().ToUpperInvariant()}' already exists.");
        }
    }

    public async Task<(Product? Product, bool NotFound, string? Error)> UpdateProductAsync(int id, UpdateProductRequest request)
    {
        await using var conn = db.CreateConnection();
        try
        {
            const string sql = """
                UPDATE products
                SET category_id = @CategoryId,
                    name = @Name,
                    sku = @Sku,
                    description = @Description,
                    image_url = @ImageUrl,
                    featured = @Featured,
                    price = @Price,
                    stock = @Stock
                WHERE id = @Id;
                """;
            var affected = await conn.ExecuteAsync(sql, new
            {
                Id = id,
                request.CategoryId,
                Name = request.Name.Trim(),
                Sku = request.Sku.Trim().ToUpperInvariant(),
                Description = NullIfWhiteSpace(request.Description),
                ImageUrl = NullIfWhiteSpace(request.ImageUrl),
                request.Featured,
                request.Price,
                request.Stock
            });
            if (affected == 0)
            {
                return (null, true, null);
            }

            return (await GetProductAsync(id), false, null);
        }
        catch (MySqlException ex) when (ex.Number == 1452)
        {
            return (null, false, $"Category {request.CategoryId} does not exist.");
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return (null, false, $"SKU '{request.Sku.Trim().ToUpperInvariant()}' already exists.");
        }
    }

    public async Task<(bool Deleted, string? Error)> DeleteProductAsync(int id)
    {
        await using var conn = db.CreateConnection();
        try
        {
            var affected = await conn.ExecuteAsync("DELETE FROM products WHERE id = @Id;", new { Id = id });
            return (affected > 0, null);
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            return (false, "Cannot delete product because it is referenced by existing orders.");
        }
    }

    public async Task<IReadOnlyList<ProductReview>> GetProductReviewsAsync(int productId)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            SELECT id AS Id,
                   product_id AS ProductId,
                   user_id AS UserId,
                   user_name AS UserName,
                   rating AS Rating,
                   comment AS Comment,
                   created_at_utc AS CreatedAtUtc
            FROM product_reviews
            WHERE product_id = @ProductId
            ORDER BY id DESC;
            """;
        var rows = await conn.QueryAsync<ProductReview>(sql, new { ProductId = productId });
        return rows.ToList();
    }

    public async Task<(ProductReview? Review, bool ProductNotFound, string? Error)> UpsertProductReviewAsync(
        int productId,
        int userId,
        string userName,
        CreateReviewRequest request)
    {
        if (request.Rating is < 1 or > 5)
        {
            return (null, false, "Rating must be between 1 and 5.");
        }

        var comment = request.Comment?.Trim() ?? string.Empty;
        if (comment.Length is 0 or > 1000)
        {
            return (null, false, "Comment is required (max 1000 characters).");
        }

        if (await GetProductAsync(productId) is null)
        {
            return (null, true, null);
        }

        await using var conn = db.CreateConnection();
        const string upsertSql = """
            INSERT INTO product_reviews (product_id, user_id, user_name, rating, comment)
            VALUES (@ProductId, @UserId, @UserName, @Rating, @Comment)
            ON DUPLICATE KEY UPDATE
                user_name = VALUES(user_name),
                rating = VALUES(rating),
                comment = VALUES(comment),
                created_at_utc = CURRENT_TIMESTAMP;
            """;
        await conn.ExecuteAsync(upsertSql, new
        {
            ProductId = productId,
            UserId = userId,
            UserName = userName,
            request.Rating,
            Comment = comment
        });

        const string selectSql = """
            SELECT id AS Id,
                   product_id AS ProductId,
                   user_id AS UserId,
                   user_name AS UserName,
                   rating AS Rating,
                   comment AS Comment,
                   created_at_utc AS CreatedAtUtc
            FROM product_reviews
            WHERE product_id = @ProductId AND user_id = @UserId;
            """;
        var review = await conn.QuerySingleAsync<ProductReview>(selectSql, new { ProductId = productId, UserId = userId });
        return (review, false, null);
    }

    public async Task<bool> DeleteProductReviewAsync(int productId, int reviewId, int? restrictToUserId)
    {
        await using var conn = db.CreateConnection();
        const string sql = """
            DELETE FROM product_reviews
            WHERE id = @ReviewId
              AND product_id = @ProductId
              AND (@UserId IS NULL OR user_id = @UserId);
            """;
        var affected = await conn.ExecuteAsync(sql, new { ReviewId = reviewId, ProductId = productId, UserId = restrictToUserId });
        return affected > 0;
    }

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
