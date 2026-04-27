using EmployeeApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeApp.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context, ILogger logger)
        {
            bool hasEmployees = await context.Employees.AnyAsync();
            if (hasEmployees)
            {
                logger.LogInformation("Database already seeded");
                return;
            }

            var employees = new List<Employee>
            {
                new()
                {
                    FirstName = "สมชาย",
                    LastName = "ใจดี",
                    Address = "123/45 แขวงบางนา เขตบางนา กรุงเทพฯ",
                    BirthDate = new DateOnly(1990, 5, 12),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "สุภาวดี",
                    LastName = "ทองสุข",
                    Address = "88/9 ต.ในเมือง อ.เมือง ขอนแก่น",
                    BirthDate = new DateOnly(1995, 11, 3),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "กิตติพงษ์",
                    LastName = "แสงแก้ว",
                    Address = "45 หมู่ 2 ต.สุเทพ อ.เมือง เชียงใหม่",
                    BirthDate = new DateOnly(1988, 2, 20),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "พรทิพย์",
                    LastName = "ศรีสวัสดิ์",
                    Address = "77/1 แขวงห้วยขวาง เขตห้วยขวาง กรุงเทพฯ",
                    BirthDate = new DateOnly(1992, 7, 15),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "ณัฐวุฒิ",
                    LastName = "บุญมี",
                    Address = "9/9 ต.ปากเกร็ด อ.ปากเกร็ด นนทบุรี",
                    BirthDate = new DateOnly(1998, 1, 9),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "อรอนงค์",
                    LastName = "แก้วมณี",
                    Address = "56 หมู่ 5 ต.บ้านฉาง อ.บ้านฉาง ระยอง",
                    BirthDate = new DateOnly(1993, 9, 25),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "ธนากร",
                    LastName = "ชัยชนะ",
                    Address = "101 ต.คลองหนึ่ง อ.คลองหลวง ปทุมธานี",
                    BirthDate = new DateOnly(1985, 12, 30),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "วรรณิภา",
                    LastName = "คำหล้า",
                    Address = "33 ต.ในเวียง อ.เมือง น่าน",
                    BirthDate = new DateOnly(2000, 4, 18),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "เอกชัย",
                    LastName = "พงษ์ศิริ",
                    Address = "72/3 ต.หาดใหญ่ อ.หาดใหญ่ สงขลา",
                    BirthDate = new DateOnly(1991, 8, 7),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                },
                new()
                {
                    FirstName = "ชลธิชา",
                    LastName = "อินทร์แก้ว",
                    Address = "19/6 ต.แม่เหียะ อ.เมือง เชียงใหม่",
                    BirthDate = new DateOnly(1997, 3, 22),
                    CreatedAt = DateTime.Now,
                    CreatedBy = "Administrator"
                }
            };

            await context.Employees.AddRangeAsync(employees);
            await context.SaveChangesAsync();

            logger.LogInformation("Database seeded with {Count} employees.", employees.Count);
        }
    }
}
