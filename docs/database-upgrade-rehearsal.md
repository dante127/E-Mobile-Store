# Database upgrade rehearsal checklist

Use this procedure before any production schema upgrade. The repository does
not contain a production database, and an operator must run the rehearsal
against an isolated restore of the target database.

## 1. Prepare an isolated restore

1. Take a verified backup of the target SQL Server database and record its
   source name, backup timestamp, and restore point.
2. Restore that backup to a **separate database name** on a non-production SQL
   Server/LocalDB instance. Never point this rehearsal at the live database.
3. In SQL Server Management Studio, record the restored database's logical
   data/log file names and confirm the restore is online.
4. Use this database-only connection string in the PowerShell/Visual Studio
   process that runs EF migrations (replace the instance/database as needed):

   ```powershell
   $env:EMOBILESTORE_CONNECTION_STRING = 'Server=(localdb)\MSSQLLocalDB;Database=MobileStore_Rehearsal;Integrated Security=true;MultipleActiveResultSets=true'
   ```

   The variable overrides `DefaultConnection` in `ApplicationDbContext`. Verify
   that the name in the connection string is the **restored copy**, not the
   production database.

## 2. Capture the pre-upgrade state

Run these queries against the restored copy and save the results with the
change record. They expose the values that will be rounded when SQL `float`
columns become `decimal(18,2)`:

```sql
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, NUMERIC_PRECISION, NUMERIC_SCALE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE (TABLE_NAME = 'Products' AND COLUMN_NAME = 'price')
   OR (TABLE_NAME = 'Orders' AND COLUMN_NAME = 'Payment');

SELECT ProductId, price,
       TRY_CONVERT(decimal(18,2), price) AS PriceAfterConversion
FROM dbo.Products
WHERE price IS NOT NULL
  AND TRY_CONVERT(decimal(18,2), price) IS NOT NULL
  AND price <> ROUND(price, 2);

SELECT ProductId, price
FROM dbo.Products
WHERE price IS NOT NULL
  AND TRY_CONVERT(decimal(18,2), price) IS NULL;

SELECT OrderId, Payment,
       CONVERT(decimal(18,2), Payment) AS PaymentAfterConversion
FROM dbo.Orders
WHERE Payment IS NOT NULL
  AND Payment <> ROUND(Payment, 2);

SELECT OrderId, Payment
FROM dbo.Orders
WHERE Payment IS NOT NULL
  AND TRY_CONVERT(decimal(18,2), Payment) IS NULL;
```

Review rows returned by the rounding queries; these are values that will
change to the nearest cent. The `TRY_CONVERT` queries identify values that
cannot fit `decimal(18,2)`; resolve those before proceeding.

## 3. Generate and review the EF migration script

Open the solution in Visual Studio, open **Tools → NuGet Package Manager →
Package Manager Console**, select `EMobileStore` as the Default project, and
run:

```powershell
Update-Database -Script -Verbose
```

Review the generated script before applying it. Confirm it includes the
`Products.price` and `Orders.Payment` conversions to `decimal(18,2)`, the
`ProductRatings` table plus its unique `(ProductId, UserId)` index, nullable
shipping/order-group columns added to `Orders` for older order rows, and the
`DisplayName` column added to `AspNetUsers`. Check the script for unintended
table/column drops, unexpected data loss, or changes to other legacy columns.
The legacy-password purge is issued by `Configuration.Seed` during
`Update-Database`; review that code separately and verify its result after the
update. Do not continue if the output does not match the model or if the SQL
targets a database other than the restored copy.

## 4. Apply to the restored copy and verify

With the same `EMOBILESTORE_CONNECTION_STRING` still set, apply the migration:

```powershell
Update-Database -Verbose
```

Then verify the schema and rating constraints:

```sql
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, NUMERIC_PRECISION, NUMERIC_SCALE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE (TABLE_NAME = 'Products' AND COLUMN_NAME = 'price')
   OR (TABLE_NAME = 'Orders' AND COLUMN_NAME = 'Payment');

SELECT OBJECT_ID(N'dbo.ProductRatings', N'U') AS ProductRatingsTableId;

SELECT name, is_unique
FROM sys.indexes
WHERE object_id = OBJECT_ID(N'dbo.ProductRatings')
  AND name = N'IX_ProductRating_Product_User';

SELECT COUNT(*) AS LegacyPlaintextPasswordCount
FROM dbo.Customers
WHERE Password IS NOT NULL;
```

Expected: both money columns are `decimal` with precision `18` and scale `2`;
`ProductRatingsTableId` is non-null; the named rating index is unique; and
`LegacyPlaintextPasswordCount` is zero.
Confirm row counts, catalog prices, and order totals against the saved pre-upgrade
results. Run the application and the NUnit tests against the restored copy,
including a price update and a rating insert/update. Record any data deltas.

## 5. Production rollout and rollback

Only after the rehearsal is accepted:

1. Take a fresh production backup and verify that it can be restored.
2. Publish with Release settings and `AutoMigrateDatabase=false`.
3. Set `EMOBILESTORE_CONNECTION_STRING` (or the protected
   `DefaultConnection`) to production only in the deployment environment.
4. Apply the reviewed migration during the approved maintenance window, then
   run the post-upgrade verification queries and smoke tests.
5. If schema or data checks fail, stop the rollout and restore the pre-upgrade
   backup using the database operator's rollback procedure. Do not turn on
   runtime auto-migrations as a rollback mechanism.

This checklist is procedural, not evidence that a real customer database has
already been rehearsed. No production or restored customer database is present
in this repository workspace.
