using Dapper;
using StoreApi.Modules.Catalog;
using StoreApi.Shared.Database;

namespace StoreApi.Modules.Wishlist;

public sealed class WishlistRepository(DbConnectionFactory db, CatalogRepository catalog)
{
    public async Task<IReadOnlyList<Product>> GetWishlistProductsAsync(int userId)
    {
        await using var conn = db.CreateConnection();
        const string sql = CatalogRepository.ProductSelectSql + """
             INNER JOIN wishlist_items w ON w.product_id = p.id
             WHERE w.user_id = @UserId
             ORDER BY w.id DESC;
            """;
        var rows = await conn.QueryAsync<Product>(sql, new { UserId = userId });
        return rows.ToList();
    }

    public async Task<bool> AddToWishlistAsync(int userId, int productId)
    {
        if (await catalog.GetProductAsync(productId) is null)
        {
            return false;
        }

        await using var conn = db.CreateConnection();
        const string sql = """
            INSERT IGNORE INTO wishlist_items (user_id, product_id)
            VALUES (@UserId, @ProductId);
            """;
        await conn.ExecuteAsync(sql, new { UserId = userId, ProductId = productId });
        return true;
    }

    public async Task<bool> RemoveFromWishlistAsync(int userId, int productId)
    {
        await using var conn = db.CreateConnection();
        var affected = await conn.ExecuteAsync(
            "DELETE FROM wishlist_items WHERE user_id = @UserId AND product_id = @ProductId;",
            new { UserId = userId, ProductId = productId });
        return affected > 0;
    }
}
