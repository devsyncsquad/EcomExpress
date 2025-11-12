using EcomExpress.Model.APISchidules;

namespace EcomExpress.Services
{
    public interface IApiScheduleService
    {
        Task<List<APIs>> GetAllApi();
        Task<APIs> GetByIdApi(int id);
        Task<APIs> AddApi(APIs api);
        Task<APIs> UpdateApi(APIs api);
        Task<bool> DeleteApi(int id);

        Task<List<ApiSchedule>> GetAllApiSchedule();
        Task<ApiSchedule> GetByIdApiSchedule(int id);
        Task<ApiSchedule> AddApiSchedule(ApiSchedule schedule);
        Task<ApiSchedule> UpdateApiSchedule(ApiSchedule schedule);
        Task<bool> DeleteApiSchedule(int id);

        Task<List<APILog>> GetAllApiLogs();
        Task<APILog> AddApiLog(APILog log);
    }
}
