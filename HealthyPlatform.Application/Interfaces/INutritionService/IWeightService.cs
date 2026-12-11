using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Nutrition.Weight;
using HealthyPlatform.Application.DTOs.Profile;
using HealthyPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces
{
    public interface IWeightService
    {
        // دالة الجزء الأول: تحديث الوزن وإعادة حساب السعرات
        Task<ApiResponse<WeightResultDto>> LogWeightAsync(string userId, LogWeightDto dto);

        // سجلات الوزن في فترة (from و to اختياريين) عشان شاشة تطور الوزن
        Task<ApiResponse<List<WeightLogDto>>> GetRangeAsync(string userId, DateTime? from, DateTime? to);


    }
}
