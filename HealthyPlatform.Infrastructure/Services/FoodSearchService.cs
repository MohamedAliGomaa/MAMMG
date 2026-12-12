using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthyPlatform.Infrastructure.Services
{
    public class FoodSearchService : IFoodSearchService
    {
        private readonly ApplicationDbContext _db;
        public FoodSearchService(ApplicationDbContext db ) 
        {
            _db = db;
        }

        #region SearchFoodsAsync
        // بتبحث عن الأكلات بالاسم، ولو اتبعت Category بتفلتر بيها (إفطار/غداء/عشاء/سناك)
        // ولو اتبعت lang=ar بيرجع الاسم العربي في Name (وبيبحث فيه كمان) لو موجود
        public async Task<IEnumerable<FoodItemDto>> SearchFoodsAsync(string query, string? category = null, string? lang = null)
        {
            var arabic = string.Equals(lang?.Trim(), "ar", StringComparison.OrdinalIgnoreCase);

            var foods = _db.FoodItems.AsQueryable();

            // فلتر الوجبة: لما الفرونت يفتح خطوة "اختار الإفطار" يبعت category=Breakfast
            if (!string.IsNullOrWhiteSpace(category))
                foods = foods.Where(f => f.Category == category);

            // فلتر الاسم (بالعربي كمان لو الطلب عربي)
            if (!string.IsNullOrWhiteSpace(query))
            {
                foods = arabic
                    ? foods.Where(f => EF.Functions.Like(f.Name, $"%{query}%")
                                    || (f.NameAr != null && EF.Functions.Like(f.NameAr, $"%{query}%")))
                    : foods.Where(f => EF.Functions.Like(f.Name, $"%{query}%"));
            }
            else if (string.IsNullOrWhiteSpace(category))
                foods = foods.OrderBy(f => f.Name).Take(10);   // مفيش بحث ولا فلتر: أول 10 كأمثلة

            var result = await foods
                .OrderBy(f => f.Name)
                .Select(f => new FoodItemDto(
                    f.Id,
                    arabic && f.NameAr != null ? f.NameAr : f.Name,
                    f.Category,
                    f.CaloriesPer100g,
                    f.ProteinPer100g,
                    f.CarbsPer100g,
                    f.FatPer100g,
                    f.NameAr))
                .ToListAsync();

            return result;
        }
        #endregion
    }
}
