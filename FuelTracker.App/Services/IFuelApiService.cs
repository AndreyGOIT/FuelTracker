using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FuelTracker.App.Models;

namespace FuelTracker.App.Services
{
    public interface IFuelApiService
    {
        Task<List<FuelEntry>> GetAllAsync();
        Task<bool> AddAsync(FuelEntryCreateModel entry);
    }
}
