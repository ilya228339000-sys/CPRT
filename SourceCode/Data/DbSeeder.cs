using AutoPartsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsApp.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Поставщики
        if (!await db.Suppliers.AnyAsync())
        {
            db.Suppliers.AddRange(
                new Supplier { Name = "АвтоДеталь Плюс",  Phone = "+7 (495) 123-45-67", Email = "info@autodetalplus.ru",  Address = "г. Москва, ул. Промышленная, 12" },
                new Supplier { Name = "ТехноМотор",        Phone = "+7 (812) 987-65-43", Email = "sales@technomotor.ru",   Address = "г. Санкт-Петербург, пр. Энергетиков, 45" },
                new Supplier { Name = "ЗапчастиОпт",       Phone = "+7 (343) 555-11-22", Email = "opt@zapchasti.ru",       Address = "г. Екатеринбург, ул. Машиностроителей, 8" }
            );
            await db.SaveChangesAsync();
        }

        // Запчасти
        if (!await db.Parts.AnyAsync())
        {
            var sids = await db.Suppliers.Select(s => s.Id).ToListAsync();
            db.Parts.AddRange(
                new Part { Article = "FLT-001", Name = "Масляный фильтр MANN W712/75",      Category = "Фильтры",   UnitPrice = 450.00m,  Description = "Масляный фильтр для двигателей VAG",        SupplierId = sids[0] },
                new Part { Article = "FLT-002", Name = "Воздушный фильтр BOSCH S0026",       Category = "Фильтры",   UnitPrice = 680.00m,  Description = "Воздушный фильтр универсальный",            SupplierId = sids[0] },
                new Part { Article = "FLT-003", Name = "Топливный фильтр MAHLE KL147",       Category = "Фильтры",   UnitPrice = 520.00m,  Description = "Топливный фильтр дизельный",                SupplierId = sids[1] },
                new Part { Article = "BRK-001", Name = "Тормозные колодки BREMBO P85020",    Category = "Тормоза",   UnitPrice = 2800.00m, Description = "Передние тормозные колодки",                SupplierId = sids[1] },
                new Part { Article = "BRK-002", Name = "Тормозной диск BOSCH 0986479441",    Category = "Тормоза",   UnitPrice = 3200.00m, Description = "Передний тормозной диск вентилируемый",     SupplierId = sids[1] },
                new Part { Article = "ENG-001", Name = "Свеча зажигания NGK BKR6E",          Category = "Двигатель", UnitPrice = 180.00m,  Description = "Свеча зажигания стандартная",               SupplierId = sids[2] },
                new Part { Article = "ENG-002", Name = "Ремень ГРМ GATES T43139",            Category = "Двигатель", UnitPrice = 1950.00m, Description = "Ремень газораспределительного механизма",   SupplierId = sids[2] },
                new Part { Article = "SUS-001", Name = "Амортизатор SACHS 312 953",          Category = "Подвеска",  UnitPrice = 4500.00m, Description = "Передний амортизатор",                      SupplierId = sids[0] },
                new Part { Article = "SUS-002", Name = "Шаровая опора LEMFORDER 37733",      Category = "Подвеска",  UnitPrice = 1200.00m, Description = "Нижняя шаровая опора",                      SupplierId = sids[2] },
                new Part { Article = "ELC-001", Name = "Аккумулятор VARTA 60Ah",             Category = "Электрика", UnitPrice = 6800.00m, Description = "Аккумуляторная батарея 60Ah 540A",          SupplierId = sids[1] }
            );
            await db.SaveChangesAsync();
        }

        // Складские остатки
        if (!await db.Stock.AnyAsync())
        {
            var pids = await db.Parts.Select(p => p.Id).ToListAsync();
            db.Stock.AddRange(pids.Select((id, i) => new StockItem
            {
                PartId = id,
                Quantity = (i + 1) * 5,
                UpdatedAt = DateTime.UtcNow
            }));
            await db.SaveChangesAsync();
        }

        // Заказы
        if (!await db.Orders.AnyAsync())
        {
            var sids = await db.Suppliers.Select(s => s.Id).ToListAsync();
            var parts = await db.Parts.Select(p => new { p.Id, p.UnitPrice }).ToListAsync();

            db.Orders.AddRange(
                new Order
                {
                    OrderNumber = "ORD-2024-001", SupplierId = sids[0], Status = "completed",
                    CreatedAt = DateTime.UtcNow.AddDays(-30), TotalAmount = 5630.00m,
                    Items = new List<OrderItem>
                    {
                        new() { PartId = parts[0].Id, Quantity = 5, UnitPrice = parts[0].UnitPrice },
                        new() { PartId = parts[1].Id, Quantity = 3, UnitPrice = parts[1].UnitPrice },
                        new() { PartId = parts[7].Id, Quantity = 1, UnitPrice = parts[7].UnitPrice },
                    }
                },
                new Order
                {
                    OrderNumber = "ORD-2024-002", SupplierId = sids[1], Status = "processing",
                    CreatedAt = DateTime.UtcNow.AddDays(-7), TotalAmount = 12600.00m,
                    Items = new List<OrderItem>
                    {
                        new() { PartId = parts[3].Id, Quantity = 2, UnitPrice = parts[3].UnitPrice },
                        new() { PartId = parts[4].Id, Quantity = 2, UnitPrice = parts[4].UnitPrice },
                        new() { PartId = parts[9].Id, Quantity = 1, UnitPrice = parts[9].UnitPrice },
                    }
                },
                new Order
                {
                    OrderNumber = "ORD-2024-003", SupplierId = sids[2], Status = "new",
                    CreatedAt = DateTime.UtcNow.AddDays(-1), TotalAmount = 4890.00m,
                    Items = new List<OrderItem>
                    {
                        new() { PartId = parts[5].Id, Quantity = 8, UnitPrice = parts[5].UnitPrice },
                        new() { PartId = parts[6].Id, Quantity = 1, UnitPrice = parts[6].UnitPrice },
                        new() { PartId = parts[8].Id, Quantity = 1, UnitPrice = parts[8].UnitPrice },
                    }
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
