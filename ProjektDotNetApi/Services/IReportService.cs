using System;
using System.Collections.Generic;
using ProjektDotNetApi.Models;

namespace ProjektDotNetApi.Services
{
    public interface IReportService
    {
        /// <summary>
        /// Get sales records for a given month/year.
        /// </summary>
        IEnumerable<SalesRecord> GetMonthlySales(int year, int month);
    }
}
