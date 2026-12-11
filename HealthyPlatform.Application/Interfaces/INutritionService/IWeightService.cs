using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.Weight;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IWeightService
    {
        // تحديث الوزن وإعادة حساب السعرات
        Task<ApiResponse<WeightResultDto>> LogWeightAsync(string userId, LogWeightDto dto);

        // سجلات الوزن في فترة (from و to اختياريين) عشان شاشة تطور الوزن
        Task<ApiResponse<List<WeightLogDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to);

        // تعديل سجل وزن موجود
        Task<ApiResponse<WeightLogDto>> UpdateAsync(string userId, int id, UpdateWeightLogDto dto);

        // حذف سجل وزن
        Task<ApiResponse<bool>> DeleteAsync(string userId, int id);
    }
}
