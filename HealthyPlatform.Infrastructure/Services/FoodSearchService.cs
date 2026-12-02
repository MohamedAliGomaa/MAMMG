using HealthyPlatform.Application.DTOs.Nutrition;
using HealthyPlatform.Application.Interfaces;
using HealthyPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        public async Task<IEnumerable<FoodItemDto>> SearchFoodsAsync(string query, string? category = null)
        {
            var foods = _db.FoodItems.AsQueryable();

            // فلتر الوجبة: لما الفرونت يفتح خطوة "اختار الإفطار" يبعت category=Breakfast
            if (!string.IsNullOrWhiteSpace(category))
                foods = foods.Where(f => f.Category == category);

            // فلتر الاسم
            if (!string.IsNullOrWhiteSpace(query))
                foods = foods.Where(f => EF.Functions.Like(f.Name, $"%{query}%"));
            else if (string.IsNullOrWhiteSpace(category))
                foods = foods.OrderBy(f => f.Name).Take(10);   // مفيش بحث ولا فلتر: أول 10 كأمثلة

            return await foods
                .OrderBy(f => f.Name)
                .Select(f => new FoodItemDto(f.Id, f.Name, f.Category, f.CaloriesPer100g, f.ProteinPer100g, f.CarbsPer100g, f.FatPer100g))
                .ToListAsync();
        }
        #endregion
    }
}
