# StreamCart Project - Issues Faced (Recap)

**Date:** 01/10/2025


## **1. Entity Framework Core & Migrations**

* **Issue:** `Update-Database` failing with login error.
* **Error:** `Login failed for user 'Guest'`.
* **Root Cause:** Connection string misconfiguration, Trusted_Connection causing conflict.
* **Resolution:**

  * Added `Trusted_Connection=False`.
  * Hardcoded connection string in design-time factory for testing.
  * Verified SQL Server container running and accessible via `sqlcmd` and Visual Studio.

---

## **2. Multiple DbContexts**

* **Issue:** Having `OrderDbContext` and `InventoryDbContext` both in infrastructure but registered in separate APIs.
* **Challenges:** Ensuring correct DI registration and usage of design-time factories.
* **Resolution:**

  * Created generic `DatabaseContextFactory<T>`.
  * Registered each DbContext and factory separately in respective API projects.

---

## **3. Generic Database Context Factory**

* **Issue:** Initial generic factory unable to create DbContext instance.
* **Root Cause:** Incorrect constructor mapping for DbContext options.
* **Resolution:**

  * Updated factory to accept `Func<DbContextOptions<T>, T>`.
  * Configured options via `Action<DbContextOptionsBuilder>`.
  * Ensured DI registration properly resolves factories.

---

## **4. Kafka Consumer & Hosted Service**

* **Issue:** Multiple DI errors while running APIs.

  * `Unable to resolve service for type 'System.String'`
  * `Cannot consume scoped service from singleton`
  * `Unable to resolve service for type 'IInventoryRepository'`
* **Root Cause:** Singleton background service trying to consume scoped services.
* **Resolution:**

  * Used `IServiceScopeFactory` to create a scope inside `InventoryConsumerService`.
  * Scoped dependencies like `IEventHandler<OrderCreatedEvent>` resolved within that scope.
