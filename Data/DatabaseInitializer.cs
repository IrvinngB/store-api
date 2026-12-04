using Dapper;
using MySqlConnector;
using StoreApi.Modules.Catalog;
using StoreApi.Modules.Identity;

namespace StoreApi.Data;

/// <summary>
/// Ensures the MySQL database, schema, migrations, and rich natural-store seed data exist on startup.
/// </summary>
public sealed class DatabaseInitializer(IConfiguration configuration, ILogger<DatabaseInitializer> logger)
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var builder = new MySqlConnectionStringBuilder(_connectionString);
        var databaseName = builder.Database;
        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException("Database name must be specified in DefaultConnection.");
        }

        builder.Database = string.Empty;

        await using (var serverConn = new MySqlConnection(builder.ConnectionString))
        {
            await serverConn.OpenAsync(cancellationToken);
            var safeDbName = databaseName.Replace("`", "``");
            await serverConn.ExecuteAsync($"CREATE DATABASE IF NOT EXISTS `{safeDbName}`;");
        }

        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync(cancellationToken);

        const string createTablesSql = """
            CREATE TABLE IF NOT EXISTS categories (
                id INT AUTO_INCREMENT PRIMARY KEY,
                name VARCHAR(100) NOT NULL UNIQUE,
                description VARCHAR(255) NULL,
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );

            CREATE TABLE IF NOT EXISTS products (
                id INT AUTO_INCREMENT PRIMARY KEY,
                category_id INT NOT NULL,
                name VARCHAR(150) NOT NULL,
                sku VARCHAR(64) NOT NULL UNIQUE,
                description TEXT NULL,
                image_url VARCHAR(500) NULL,
                featured TINYINT(1) NOT NULL DEFAULT 0,
                price DECIMAL(10, 2) NOT NULL,
                stock INT NOT NULL DEFAULT 0,
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                updated_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                CONSTRAINT fk_products_category FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE RESTRICT
            );

            CREATE TABLE IF NOT EXISTS users (
                id INT AUTO_INCREMENT PRIMARY KEY,
                email VARCHAR(150) NOT NULL UNIQUE,
                name VARCHAR(150) NOT NULL,
                password_hash VARCHAR(100) NOT NULL,
                role VARCHAR(32) NOT NULL DEFAULT 'customer',
                phone VARCHAR(40) NULL,
                default_address VARCHAR(255) NULL,
                default_city VARCHAR(100) NULL,
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );

            CREATE TABLE IF NOT EXISTS orders (
                id INT AUTO_INCREMENT PRIMARY KEY,
                user_id INT NULL,
                customer_name VARCHAR(150) NOT NULL,
                customer_email VARCHAR(150) NOT NULL,
                status VARCHAR(32) NOT NULL DEFAULT 'pending',
                subtotal DECIMAL(12, 2) NOT NULL DEFAULT 0,
                discount_amount DECIMAL(12, 2) NOT NULL DEFAULT 0,
                coupon_code VARCHAR(40) NULL,
                total DECIMAL(12, 2) NOT NULL,
                shipping_address VARCHAR(255) NULL,
                shipping_city VARCHAR(100) NULL,
                shipping_phone VARCHAR(40) NULL,
                payment_method VARCHAR(40) NOT NULL DEFAULT 'card',
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                CONSTRAINT fk_orders_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL
            );

            CREATE TABLE IF NOT EXISTS order_items (
                id INT AUTO_INCREMENT PRIMARY KEY,
                order_id INT NOT NULL,
                product_id INT NOT NULL,
                product_name VARCHAR(150) NOT NULL,
                quantity INT NOT NULL,
                unit_price DECIMAL(10, 2) NOT NULL,
                subtotal DECIMAL(12, 2) NOT NULL,
                CONSTRAINT fk_order_items_order FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE CASCADE,
                CONSTRAINT fk_order_items_product FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE RESTRICT
            );

            CREATE TABLE IF NOT EXISTS product_reviews (
                id INT AUTO_INCREMENT PRIMARY KEY,
                product_id INT NOT NULL,
                user_id INT NOT NULL,
                user_name VARCHAR(150) NOT NULL,
                rating INT NOT NULL,
                comment VARCHAR(1000) NOT NULL,
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                UNIQUE KEY uq_review_product_user (product_id, user_id),
                CONSTRAINT fk_reviews_product FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE,
                CONSTRAINT fk_reviews_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS wishlist_items (
                id INT AUTO_INCREMENT PRIMARY KEY,
                user_id INT NOT NULL,
                product_id INT NOT NULL,
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                UNIQUE KEY uq_wishlist_user_product (user_id, product_id),
                CONSTRAINT fk_wishlist_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
                CONSTRAINT fk_wishlist_product FOREIGN KEY (product_id) REFERENCES products(id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS coupons (
                id INT AUTO_INCREMENT PRIMARY KEY,
                code VARCHAR(40) NOT NULL UNIQUE,
                description VARCHAR(255) NULL,
                discount_type VARCHAR(16) NOT NULL,
                discount_value DECIMAL(10, 2) NOT NULL,
                min_order_amount DECIMAL(12, 2) NOT NULL DEFAULT 0,
                is_active TINYINT(1) NOT NULL DEFAULT 1,
                created_at_utc DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );
            """;

        await conn.ExecuteAsync(createTablesSql);
        await EnsureSchemaColumnsAsync(conn, databaseName);

        await EnsureDefaultAdminAsync(conn);
        await EnsureSeedUsersAsync(conn);
        await EnsureNaturalCatalogAsync(conn, databaseName);
        await EnsureDefaultCouponsAsync(conn);
        await EnsureSeedReviewsAndOrdersAsync(conn);
    }

    private static async Task EnsureSchemaColumnsAsync(MySqlConnection conn, string databaseName)
    {
        await EnsureOrdersUserColumnAsync(conn, databaseName);

        await EnsureColumnAsync(conn, databaseName, "products", "description", "TEXT NULL");
        await EnsureColumnAsync(conn, databaseName, "products", "image_url", "VARCHAR(500) NULL");
        await EnsureColumnAsync(conn, databaseName, "products", "featured", "TINYINT(1) NOT NULL DEFAULT 0");

        await EnsureColumnAsync(conn, databaseName, "users", "phone", "VARCHAR(40) NULL");
        await EnsureColumnAsync(conn, databaseName, "users", "default_address", "VARCHAR(255) NULL");
        await EnsureColumnAsync(conn, databaseName, "users", "default_city", "VARCHAR(100) NULL");
        await EnsureColumnAsync(conn, databaseName, "users", "default_lat", "DECIMAL(10, 7) NULL");
        await EnsureColumnAsync(conn, databaseName, "users", "default_lng", "DECIMAL(10, 7) NULL");

        await EnsureColumnAsync(conn, databaseName, "orders", "subtotal", "DECIMAL(12, 2) NOT NULL DEFAULT 0");
        await EnsureColumnAsync(conn, databaseName, "orders", "discount_amount", "DECIMAL(12, 2) NOT NULL DEFAULT 0");
        await EnsureColumnAsync(conn, databaseName, "orders", "coupon_code", "VARCHAR(40) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "shipping_address", "VARCHAR(255) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "shipping_city", "VARCHAR(100) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "shipping_phone", "VARCHAR(40) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "shipping_lat", "DECIMAL(10, 7) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "shipping_lng", "DECIMAL(10, 7) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "shipping_notes", "VARCHAR(255) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "driver_id", "INT NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "driver_name", "VARCHAR(150) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "delivered_at_utc", "DATETIME NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "payment_method", "VARCHAR(40) NOT NULL DEFAULT 'card'");
        await EnsureColumnAsync(conn, databaseName, "orders", "payment_reference", "VARCHAR(64) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "card_brand", "VARCHAR(24) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "card_last4", "VARCHAR(4) NULL");
        await EnsureColumnAsync(conn, databaseName, "orders", "paid_at_utc", "DATETIME NULL");

        await conn.ExecuteAsync("UPDATE orders SET subtotal = total WHERE subtotal = 0 AND total > 0;");
    }

    private static async Task EnsureColumnAsync(
        MySqlConnection conn,
        string databaseName,
        string tableName,
        string columnName,
        string definitionSql)
    {
        const string checkSql = """
            SELECT COUNT(*) FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = @Db AND TABLE_NAME = @Table AND COLUMN_NAME = @Column;
            """;
        var exists = await conn.ExecuteScalarAsync<int>(
            checkSql,
            new { Db = databaseName, Table = tableName, Column = columnName }) > 0;
        if (exists)
        {
            return;
        }

        await conn.ExecuteAsync($"ALTER TABLE `{tableName}` ADD COLUMN `{columnName}` {definitionSql};");
    }

    private static async Task EnsureOrdersUserColumnAsync(MySqlConnection conn, string databaseName)
    {
        const string checkSql = """
            SELECT COUNT(*) FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = @Db AND TABLE_NAME = 'orders' AND COLUMN_NAME = 'user_id';
            """;
        var exists = await conn.ExecuteScalarAsync<int>(checkSql, new { Db = databaseName }) > 0;
        if (exists)
        {
            return;
        }

        await conn.ExecuteAsync("""
            ALTER TABLE orders
                ADD COLUMN user_id INT NULL,
                ADD CONSTRAINT fk_orders_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL;
            """);
    }

    /// <summary>
    /// Seed passwords have no built-in default: a missing value must fail loudly instead of
    /// silently creating accounts with a well-known password.
    /// </summary>
    private string RequireSeedPassword(string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"{key} is not configured but is required to seed user accounts. " +
                "Set it in appsettings.Development.json (see appsettings.Development.example.json), " +
                $"user-secrets, or the {key.Replace(":", "__")} environment variable.");
        }

        return value;
    }

    private async Task EnsureDefaultAdminAsync(MySqlConnection conn)
    {
        var email = (configuration["Seed:AdminEmail"] ?? "admin@store.local").Trim().ToLowerInvariant();
        var name = configuration["Seed:AdminName"] ?? "Store Admin";

        var existingId = await conn.ExecuteScalarAsync<int?>(
            "SELECT id FROM users WHERE email = @Email;",
            new { Email = email });

        if (existingId.HasValue)
        {
            return;
        }

        // Read only when the admin must be created, so an already-seeded database needs no password config.
        var password = RequireSeedPassword("Seed:AdminPassword");

        await conn.ExecuteAsync(
            """
            INSERT INTO users (email, name, password_hash, role, phone, default_address, default_city)
            VALUES (@Email, @Name, @PasswordHash, @Role, '+507 6000-0001', 'Casa Matriz Natural Store', 'Ciudad de Panamá');
            """,
            new
            {
                Email = email,
                Name = name,
                PasswordHash = PasswordService.Hash(password),
                Role = Roles.Admin
            });
        logger.LogInformation("Seeded default admin user {Email}.", email);
    }

    private async Task EnsureSeedUsersAsync(MySqlConnection conn)
    {
        var driverCount = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM users WHERE role = 'driver';");
        if (driverCount >= 2)
        {
            return;
        }

        var defaultPasswordHash = PasswordService.Hash(RequireSeedPassword("Seed:DemoPassword"));

        const string upsertUserSql = """
            INSERT INTO users (email, name, password_hash, role, phone, default_address, default_city, default_lat, default_lng)
            VALUES (@Email, @Name, @PasswordHash, @Role, @Phone, @Address, @City, @Lat, @Lng)
            ON DUPLICATE KEY UPDATE
                default_lat = COALESCE(default_lat, VALUES(default_lat)),
                default_lng = COALESCE(default_lng, VALUES(default_lng));
            """;

        foreach (var u in SeedData.Users)
        {
            await conn.ExecuteAsync(upsertUserSql, new
            {
                u.Email,
                u.Name,
                PasswordHash = defaultPasswordHash,
                u.Role,
                u.Phone,
                u.Address,
                u.City,
                u.Lat,
                u.Lng
            });
        }

        logger.LogInformation("Seeded {Count} store accounts across admin, manager, support, driver, and customer roles.", SeedData.Users.Count);
    }

    private async Task EnsureNaturalCatalogAsync(MySqlConnection conn, string databaseName)
    {
        // Always purge legacy tech placeholder items and their order lines so the catalog stays 100% natural.
        await conn.ExecuteAsync("""
            DELETE oi FROM order_items oi
            INNER JOIN products p ON p.id = oi.product_id
            WHERE p.sku IN ('PER-KB-001', 'PER-MS-002', 'ACC-HB-001', 'DSP-MN-001', 'AUD-HP-001');

            DELETE FROM orders
            WHERE id NOT IN (SELECT order_id FROM (SELECT DISTINCT order_id FROM order_items) AS active_orders);

            DELETE FROM products
            WHERE sku IN ('PER-KB-001', 'PER-MS-002', 'ACC-HB-001', 'DSP-MN-001', 'AUD-HP-001');

            DELETE FROM categories
            WHERE name IN ('Peripherals', 'Accessories', 'Displays', 'Audio')
              AND id NOT IN (SELECT category_id FROM (SELECT DISTINCT category_id FROM products) AS active_cats);
            """);

        var productCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM products;");
        if (productCount >= 120)
        {
            return;
        }

        var categoryIdsByCode = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var cat in SeedData.Categories)
        {
            await conn.ExecuteAsync(
                """
                INSERT INTO categories (name, description)
                VALUES (@Name, @Description)
                ON DUPLICATE KEY UPDATE description = VALUES(description);
                """,
                new { cat.Name, cat.Description });

            var id = await conn.ExecuteScalarAsync<int>(
                "SELECT id FROM categories WHERE name = @Name;",
                new { cat.Name });
            categoryIdsByCode[cat.Code] = id;
        }

        const string upsertProductSql = """
            INSERT INTO products (category_id, name, sku, description, featured, price, stock)
            VALUES (@CategoryId, @Name, @Sku, @Description, @Featured, @Price, @Stock)
            ON DUPLICATE KEY UPDATE
                category_id = VALUES(category_id),
                name = VALUES(name),
                description = VALUES(description),
                featured = VALUES(featured),
                price = VALUES(price);
            """;

        foreach (var p in SeedData.Products)
        {
            await conn.ExecuteAsync(upsertProductSql, new
            {
                CategoryId = categoryIdsByCode[p.CategoryCode],
                p.Name,
                p.Sku,
                p.Description,
                p.Featured,
                p.Price,
                p.Stock
            });
        }

        logger.LogInformation(
            "Seeded {CategoryCount} natural categories and {ProductCount} organic/natural products into {Database}.",
            SeedData.Categories.Count,
            SeedData.Products.Count,
            databaseName);
    }

    private static async Task EnsureDefaultCouponsAsync(MySqlConnection conn)
    {
        const string sql = """
            INSERT IGNORE INTO coupons (code, description, discount_type, discount_value, min_order_amount, is_active)
            VALUES (@Code, @Description, @DiscountType, @DiscountValue, @MinOrderAmount, 1);
            """;

        await conn.ExecuteAsync(sql, new[]
        {
            new
            {
                Code = "NATURAL10",
                Description = "10% de descuento en toda la tienda natural",
                DiscountType = "percent",
                DiscountValue = 10m,
                MinOrderAmount = 0m
            },
            new
            {
                Code = "WELCOME10",
                Description = "10% de descuento en tu primera compra",
                DiscountType = "percent",
                DiscountValue = 10m,
                MinOrderAmount = 0m
            },
            new
            {
                Code = "TIERRA20",
                Description = "20% de descuento en compras conscientes desde $60",
                DiscountType = "percent",
                DiscountValue = 20m,
                MinOrderAmount = 60m
            },
            new
            {
                Code = "ECO15",
                Description = "$15 de descuento en pedidos desde $80",
                DiscountType = "fixed",
                DiscountValue = 15m,
                MinOrderAmount = 80m
            },
            new
            {
                Code = "ENVIOGRATIS",
                Description = "$8 de descuento en compras mayores a $45",
                DiscountType = "fixed",
                DiscountValue = 8m,
                MinOrderAmount = 45m
            }
        });
    }

    private async Task EnsureSeedReviewsAndOrdersAsync(MySqlConnection conn)
    {
        var reviewCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM product_reviews;");
        if (reviewCount == 0)
        {
            const string insertReviewSql = """
                INSERT IGNORE INTO product_reviews (product_id, user_id, user_name, rating, comment)
                SELECT p.id, u.id, u.name, @Rating, @Comment
                FROM products p
                CROSS JOIN users u
                WHERE p.sku = @ProductSku AND u.email = @UserEmail;
                """;

            foreach (var r in SeedData.Reviews)
            {
                await conn.ExecuteAsync(insertReviewSql, new
                {
                    r.ProductSku,
                    r.UserEmail,
                    r.Rating,
                    r.Comment
                });
            }
        }

        var orderCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM orders;");
        if (orderCount == 0)
        {
            await SeedSampleOrdersAsync(conn);
            logger.LogInformation("Seeded initial customer orders and wishlist items.");
        }

        // Backfill coordinates and sample driver assignments on orders that lacked geolocation
        await conn.ExecuteAsync("""
            UPDATE orders o
            INNER JOIN users u ON u.id = o.user_id
            SET o.shipping_lat = COALESCE(o.shipping_lat, u.default_lat, 8.9924),
                o.shipping_lng = COALESCE(o.shipping_lng, u.default_lng, -79.5248),
                o.shipping_notes = COALESCE(o.shipping_notes, 'Entregar en recepción / llamar al llegar')
            WHERE o.shipping_lat IS NULL;

            UPDATE orders o
            CROSS JOIN (SELECT id, name FROM users WHERE role = 'driver' ORDER BY id LIMIT 1) d
            SET o.driver_id = d.id,
                o.driver_name = d.name
            WHERE o.status IN ('shipped', 'delivered') AND o.driver_id IS NULL;

            UPDATE orders
            SET payment_reference = CONCAT('TXN-20261118-00', id),
                card_brand = CASE WHEN payment_method = 'card' THEN 'Visa' ELSE NULL END,
                card_last4 = CASE WHEN payment_method = 'card' THEN '4242' ELSE NULL END,
                paid_at_utc = CASE WHEN status IN ('paid', 'shipped', 'delivered') THEN COALESCE(paid_at_utc, created_at_utc) ELSE NULL END
            WHERE payment_reference IS NULL;
            """);
    }

    private static async Task SeedSampleOrdersAsync(MySqlConnection conn)
    {
        var sampleSpecs = new[]
        {
            new
            {
                Email = "cliente@tienda.local",
                Status = "paid",
                PaymentMethod = "card",
                CouponCode = (string?)"NATURAL10",
                DiscountRate = 0.10m,
                Items = new[] { ("ALM-001", 2), ("INF-001", 1), ("END-001", 1) }
            },
            new
            {
                Email = "martin.lopez@correo.local",
                Status = "shipped",
                PaymentMethod = "transfer",
                CouponCode = (string?)null,
                DiscountRate = 0m,
                Items = new[] { ("ACE-001", 1), ("FRU-001", 2), ("FRU-003", 1) }
            },
            new
            {
                Email = "elena.castro@correo.local",
                Status = "pending",
                PaymentMethod = "card",
                CouponCode = (string?)"TIERRA20",
                DiscountRate = 0.20m,
                Items = new[] { ("CUI-011", 1), ("CUI-001", 2), ("SUP-005", 1) }
            },
            new
            {
                Email = "diego.vargas@correo.local",
                Status = "paid",
                PaymentMethod = "cash_on_delivery",
                CouponCode = (string?)null,
                DiscountRate = 0m,
                Items = new[] { ("INF-003", 1), ("END-011", 2) }
            },
            new
            {
                Email = "paula.silva@correo.local",
                Status = "pending",
                PaymentMethod = "card",
                CouponCode = (string?)null,
                DiscountRate = 0m,
                Items = new[] { ("HOG-001", 2), ("HOG-009", 1), ("INF-005", 1) }
            },
            new
            {
                Email = "lucas.morales@correo.local",
                Status = "shipped",
                PaymentMethod = "transfer",
                CouponCode = (string?)"NATURAL10",
                DiscountRate = 0.10m,
                Items = new[] { ("SUP-002", 1), ("SUP-003", 1), ("FRU-007", 2) }
            }
        };

        foreach (var spec in sampleSpecs)
        {
            var user = await conn.QuerySingleOrDefaultAsync<User>(
                """
                SELECT id AS Id, name AS Name, email AS Email, phone AS Phone,
                       default_address AS DefaultAddress, default_city AS DefaultCity
                FROM users
                WHERE email = @Email;
                """,
                new { spec.Email });

            if (user is null) continue;

            var lines = new List<(int ProductId, string Name, int Qty, decimal Price, decimal Subtotal)>();
            foreach (var (sku, qty) in spec.Items)
            {
                var prod = await conn.QuerySingleOrDefaultAsync<Product>(
                    "SELECT id AS Id, name AS Name, price AS Price FROM products WHERE sku = @Sku;",
                    new { Sku = sku });
                if (prod is null) continue;
                lines.Add((prod.Id, prod.Name, qty, prod.Price, prod.Price * qty));
            }

            if (lines.Count == 0) continue;

            var subtotal = lines.Sum(l => l.Subtotal);
            var discount = Math.Round(subtotal * spec.DiscountRate, 2);
            var total = subtotal - discount;

            var orderId = await conn.ExecuteScalarAsync<int>(
                """
                INSERT INTO orders (
                    user_id, customer_name, customer_email, status,
                    subtotal, discount_amount, coupon_code, total,
                    shipping_address, shipping_city, shipping_phone, payment_method
                )
                VALUES (
                    @UserId, @CustomerName, @CustomerEmail, @Status,
                    @Subtotal, @DiscountAmount, @CouponCode, @Total,
                    @ShippingAddress, @ShippingCity, @ShippingPhone, @PaymentMethod
                );
                SELECT LAST_INSERT_ID();
                """,
                new
                {
                    UserId = user.Id,
                    CustomerName = user.Name,
                    CustomerEmail = user.Email,
                    spec.Status,
                    Subtotal = subtotal,
                    DiscountAmount = discount,
                    spec.CouponCode,
                    Total = total,
                    ShippingAddress = user.DefaultAddress,
                    ShippingCity = user.DefaultCity,
                    ShippingPhone = user.Phone,
                    spec.PaymentMethod
                });

            foreach (var line in lines)
            {
                await conn.ExecuteAsync(
                    """
                    INSERT INTO order_items (order_id, product_id, product_name, quantity, unit_price, subtotal)
                    VALUES (@OrderId, @ProductId, @ProductName, @Quantity, @UnitPrice, @Subtotal);
                    """,
                    new
                    {
                        OrderId = orderId,
                        line.ProductId,
                        ProductName = line.Name,
                        Quantity = line.Qty,
                        UnitPrice = line.Price,
                        line.Subtotal
                    });
            }
        }

        // Seed wishlist items for the primary demo customer
        await conn.ExecuteAsync("""
            INSERT IGNORE INTO wishlist_items (user_id, product_id)
            SELECT u.id, p.id
            FROM users u
            CROSS JOIN products p
            WHERE u.email = 'cliente@tienda.local'
              AND p.sku IN ('ALM-001', 'INF-001', 'INF-005', 'ACE-001', 'CUI-011', 'HOG-001', 'END-001');
            """);
    }
}
