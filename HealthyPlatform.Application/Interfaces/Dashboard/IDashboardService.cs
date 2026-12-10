using HealthyPlatform.Application.Common;
using HealthyPlatform.Application.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthyPlatform.Application.Interfaces.Dashboard
{
    // العقد: فنكشن واحدة بترجع الداشبورد كلها

    public interface IDashboardService
    {
        Task<ApiResponse<DashboardDto>> GetDashboardAsync(string userId);

    }
}
