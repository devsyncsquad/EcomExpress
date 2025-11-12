using EcomExpress.Model.APISchidules;
using EcomExpress.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcomExpress.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiScheduleController : ControllerBase
    {
        private readonly IApiScheduleService _apiService;

        public ApiScheduleController(IApiScheduleService apiService)
        {
            _apiService = apiService;
        }

        // APIs
        [HttpGet("apis")]
        public async Task<IActionResult> GetAllApis()
        {
            var apis = await _apiService.GetAllApi();
            return Ok(apis);
        }

        [HttpGet("apis/{id}")]
        public async Task<IActionResult> GetApiById(int id)
        {
            var api = await _apiService.GetByIdApi(id);
            if (api == null) return NotFound($"API with ID {id} not found.");
            return Ok(api);
        }

        [HttpPost("apis")]
        public async Task<IActionResult> CreateApi([FromBody] APIs api)
        {
            if (api == null) return BadRequest("Invalid API data.");
            var result = await _apiService.AddApi(api);
            return CreatedAtAction(nameof(GetApiById), new { id = result.ApiId }, result);
        }

        [HttpPut("apis/{id}")]
        public async Task<IActionResult> UpdateApi(int id, [FromBody] APIs api)
        {
            if (id != api.ApiId) return BadRequest("API ID mismatch.");
            var updated = await _apiService.UpdateApi(api);
            if (updated == null) return NotFound($"API with ID {id} not found.");
            return Ok(updated);
        }

        [HttpDelete("apis/{id}")]
        public async Task<IActionResult> DeleteApi(int id)
        {
            var success = await _apiService.DeleteApi(id);
            if (!success) return NotFound($"API with ID {id} not found.");
            return NoContent();
        }

        // API Schedules
        [HttpGet("schedules")]
        public async Task<IActionResult> GetAllSchedules()
        {
            var schedules = await _apiService.GetAllApiSchedule();
            return Ok(schedules);
        }

        [HttpGet("schedules/{id}")]
        public async Task<IActionResult> GetScheduleById(int id)
        {
            var schedule = await _apiService.GetByIdApiSchedule(id);
            if (schedule == null) return NotFound($"Schedule with ID {id} not found.");
            return Ok(schedule);
        }

        [HttpPost("schedules")]
        public async Task<IActionResult> CreateSchedule([FromBody] ApiSchedule schedule)
        {
            if (schedule == null) return BadRequest("Invalid schedule data.");
            var result = await _apiService.AddApiSchedule(schedule);
            return CreatedAtAction(nameof(GetScheduleById), new { id = result.ScheduleId }, result);
        }

        [HttpPut("schedules/{id}")]
        public async Task<IActionResult> UpdateSchedule(int id, [FromBody] ApiSchedule schedule)
        {
            if (id != schedule.ScheduleId) return BadRequest("Schedule ID mismatch.");
            var updated = await _apiService.UpdateApiSchedule(schedule);
            if (updated == null) return NotFound($"Schedule with ID {id} not found.");
            return Ok(updated);
        }

        [HttpDelete("schedules/{id}")]
        public async Task<IActionResult> DeleteSchedule(int id)
        {
            var deleted = await _apiService.DeleteApiSchedule(id);
            if (!deleted) return NotFound($"Schedule with ID {id} not found.");
            return NoContent();
        }

        // API Logs
        [HttpGet("logs")]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _apiService.GetAllApiLogs();
            return Ok(logs);
        }

        [HttpPost("logs")]
        public async Task<IActionResult> CreateLog([FromBody] APILog log)
        {
            if (log == null) return BadRequest("Invalid log data.");
            var created = await _apiService.AddApiLog(log);
            return Ok(created);
        }
    }
}
