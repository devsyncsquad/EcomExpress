using EcomExpress.Data;
using EcomExpress.Model.APISchidules;
using EcomExpress.Model.Stores;
using EcomExpress.Services;
using Microsoft.EntityFrameworkCore;

namespace EcomExpress.Repository
{
    public class ApiScheduleService : IApiScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ApiScheduleService> _logger;

        public ApiScheduleService(ApplicationDbContext context, ILogger<ApiScheduleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<APIs>> GetAllApi()
        {
            try
            {
                var apis = await _context.APIs.ToListAsync();
                if (!apis.Any())
                {
                    _logger.LogWarning("No APIs found.");
                    return new List<APIs>();
                }

                return apis;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching APIs: {ex.Message}");
                return new List<APIs>(); // Returning empty list on error
            }
        }

        public async Task<APIs> GetByIdApi(int id)
        {
            try
            {
                var api = await _context.Set<APIs>().FindAsync(id);
                if (api == null)
                {
                    _logger.LogWarning($"API with Id {id} not found.");
                    return null;
                }

                return api;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching API by Id {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<APIs> AddApi(APIs api)
        {
            try
            {
                if (api == null)
                {
                    _logger.LogWarning("Attempted to add a null API.");
                    return null;
                }

                api.CreatedAt = DateTime.UtcNow;
                api.UpdatedAt = DateTime.UtcNow;

                _context.Set<APIs>().Add(api);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API {api.ApiName} added successfully.");
                return api;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while adding API: {ex.Message}");
                return null;
            }
        }

        public async Task<APIs> UpdateApi(APIs api)
        {
            try
            {
                if (api == null)
                {
                    _logger.LogWarning("Attempted to update a null API.");
                    return null;
                }

                var existingApi = await _context.Set<APIs>().FindAsync(api.ApiId);
                if (existingApi == null)
                {
                    _logger.LogWarning($"API with Id {api.ApiId} not found.");
                    return null;
                }

                existingApi.ApiName = api.ApiName;
                existingApi.ApiUrl = api.ApiUrl;
                existingApi.HttpMethod = api.HttpMethod;
                existingApi.RequestBody = api.RequestBody;
                existingApi.Headers = api.Headers;
                existingApi.UpdatedAt = DateTime.UtcNow;
                existingApi.NodeJsMethod = api.NodeJsMethod;
                existingApi.IncludeInSyncing = api.IncludeInSyncing;
                existingApi.SyncDbTable = api.SyncDbTable;
                existingApi.Description = api.Description;

                _context.Entry(existingApi).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API {api.ApiName} updated successfully.");
                return existingApi;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while updating API: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteApi(int id)
        {
            try
            {
                var api = await _context.Set<APIs>().FindAsync(id);
                if (api == null)
                {
                    _logger.LogWarning($"API with Id {id} not found.");
                    return false;
                }

                _context.Set<APIs>().Remove(api);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API with Id {id} deleted successfully.");
                return true; 
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while deleting API with Id {id}: {ex.Message}");
                return false; 
            }
        }

        // Api Schedules
        public async Task<List<ApiSchedule>> GetAllApiSchedule()
        {
            try
            {
                var schedules = await _context.Set<ApiSchedule>().ToListAsync();
                if (!schedules.Any())
                {
                    _logger.LogWarning("No API schedules found.");
                    return new List<ApiSchedule>();
                }

                return schedules;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching API schedules: {ex.Message}");
                return new List<ApiSchedule>(); 
            }
        }

        public async Task<ApiSchedule> GetByIdApiSchedule(int id)
        {
            try
            {
                var schedule = await _context.Set<ApiSchedule>().FindAsync(id);
                if (schedule == null)
                {
                    _logger.LogWarning($"API schedule with Id {id} not found.");
                    return null;
                }

                return schedule;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching API schedule by Id {id}: {ex.Message}");
                return null; // Return null on error
            }
        }

        public async Task<ApiSchedule> AddApiSchedule(ApiSchedule schedule)
        {
            try
            {
                if (schedule == null)
                {
                    _logger.LogWarning("Attempted to add a null API schedule.");
                    return null;
                }

                schedule.CreatedAt = DateTime.UtcNow;
                schedule.UpdatedAt = DateTime.UtcNow;

                _context.Set<ApiSchedule>().Add(schedule);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API schedule added successfully.");
                return schedule;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while adding API schedule: {ex.Message}");
                return null; // Return null on error
            }
        }

        public async Task<ApiSchedule> UpdateApiSchedule(ApiSchedule schedule)
        {
            try
            {
                if (schedule == null)
                {
                    _logger.LogWarning("Attempted to update a null API schedule.");
                    return null; 
                }

                var existingSchedule = await _context.Set<ApiSchedule>().FindAsync(schedule.ScheduleId);
                if (existingSchedule == null)
                {
                    _logger.LogWarning($"API schedule with Id {schedule.ScheduleId} not found.");
                    return null; 
                }

                existingSchedule.ApiId = schedule.ApiId;
                existingSchedule.Frequency = schedule.Frequency;
                existingSchedule.IntervalMinutes = schedule.IntervalMinutes;
                existingSchedule.StartTime = schedule.StartTime;
                existingSchedule.EndTime = schedule.EndTime;
                existingSchedule.LastRunAt = schedule.LastRunAt;
                existingSchedule.UpdatedAt = DateTime.UtcNow;
                existingSchedule.Description = schedule.Description;
                existingSchedule.ApiRunByOrder = schedule.ApiRunByOrder;
                existingSchedule.AppId = schedule.AppId;
                existingSchedule.Enable = schedule.Enable;
                existingSchedule.InProgress = schedule.InProgress;
                existingSchedule.ProgressStartTime = schedule.ProgressStartTime;

                _context.Entry(existingSchedule).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API schedule with Id {schedule.ScheduleId} updated successfully.");
                return existingSchedule; // Return the updated schedule
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while updating API schedule: {ex.Message}");
                return null; // Return null on error
            }
        }

        public async Task<bool> DeleteApiSchedule(int id)
        {
            try
            {
                var schedule = await _context.Set<ApiSchedule>().FindAsync(id);
                if (schedule == null)
                {
                    _logger.LogWarning($"API schedule with Id {id} not found.");
                    return false; 
                }

                _context.Set<ApiSchedule>().Remove(schedule);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API schedule with Id {id} deleted successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while deleting API schedule with Id {id}: {ex.Message}");
                return false;
            }
        }

        // Api Logs 
        public async Task<List<APILog>> GetAllApiLogs()
        {
            try
            {
                return await _context.Set<APILog>().ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while fetching API logs: {ex.Message}");
                return new List<APILog>();
            }
        }

        public async Task<APILog> AddApiLog(APILog log)
        {
            try
            {
                if (log == null)
                {
                    _logger.LogWarning("Attempted to add a null API log.");
                    return null;
                }

                _context.Set<APILog>().Add(log);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"API log added successfully.");
                return log;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while adding API log: {ex.Message}");
                return null;
            }
        }
    }
}