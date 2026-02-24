using FastFood.BLL.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDTO> GetSummaryAsync(DashboardFilterDTO filter, int restaurantId);
    }
}
