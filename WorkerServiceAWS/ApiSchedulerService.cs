using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using WorkerServiceAWS.Data;

namespace WorkerServiceAWS
{
    public class ApiSchedulerService
    {
        private readonly ApplicationDbContext _context;
        private readonly ChannelServiceFactory _channelFactory;

        public ApiSchedulerService(ApplicationDbContext context, ChannelServiceFactory channelFactory)
        {
            _context = context;
            _channelFactory = channelFactory;
        }

        public async Task RunScheduledApisAsync()
        {
            try
            {
                var enabledStores = await _context.VStores
                    .FromSqlRaw("SELECT * FROM VStores WHERE StoreStatus = 'Y'")
                    .ToListAsync();

                if (!enabledStores.Any())
                {
                    Console.WriteLine("No enabled stores found.");
                    return;
                }

                var now = DateTime.UtcNow;
                var storeIds = enabledStores.Select(s => s.StoreId).ToList();

                var schedules = await _context.ApiSchedules
                    .Include(s => s.Api)
                    .Include(s => s.Store)
                    .Where(s =>
                        s.Enable == "Y" &&
                        storeIds.Contains(s.StoreId) &&
                        (s.LastRunAt == null ||
                         EF.Functions.DateDiffMinute(s.LastRunAt.Value, now) >= s.IntervalMinutes))
                    .ToListAsync();

                foreach (var schedule in schedules)
                {
                    var api = schedule.Api;
                    var store = schedule.Store;

                    try
                    {
                        var channelService = _channelFactory.GetService(api.ChannelId, store);
                        var method = channelService?.GetType().GetMethod(api.MethodName);

                        if (method == null)
                        {
                            Console.WriteLine($"❌ Method '{api.MethodName}' not found in channel service.");
                            continue;
                        }

                        var parameters = method.GetParameters();

                        object[] methodParams = parameters.Length switch
                        {
                            0 => null,
                            1 => new object[] { store },
                            2 => new object[] { store, schedule.LastRunAt },
                            _ => throw new InvalidOperationException(
                                $"Method '{api.MethodName}' expects {parameters.Length} parameters, which is not supported.")
                        };

                        var resultTask = method.Invoke(channelService, methodParams) as Task;
                        if (resultTask != null)
                        {
                            await resultTask;

                            schedule.LastRunAt = now;
                            _context.ApiSchedules.Update(schedule);
                            await _context.SaveChangesAsync();
                        }
                        else
                        {
                            Console.WriteLine($"⚠️ Method '{api.MethodName}' did not return a Task.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error running method '{api.MethodName}' for store {store.StoreName}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Scheduler failed: {ex}");
            }
        }

        //public async Task RunScheduledApisAsync()
        //{
        //    try
        //    {
        //        // 1. Fetch enabled stores using raw SQL
        //        var enabledStores = await _context.VStores
        //            .FromSqlRaw("SELECT * FROM VStores WHERE StoreStatus = 'Y'")
        //            .ToListAsync();

        //        if (!enabledStores.Any())
        //        {
        //            Console.WriteLine("No enabled stores found.");
        //            return;
        //        }

        //        var now = DateTime.UtcNow;
        //        var storeIds = enabledStores.Select(s => s.StoreId).ToList();

        //        // 2. Fetch due schedules
        //        var schedules = await _context.ApiSchedules
        //        .Include(s => s.Api)
        //        .Include(s => s.Store)
        //        .Where(s =>
        //            s.Enable == "Y" &&
        //            storeIds.Contains(s.StoreId) &&
        //            (s.LastRunAt == null ||
        //             EF.Functions.DateDiffMinute(s.LastRunAt.Value, now) >= s.IntervalMinutes))
        //        .ToListAsync();

        //        // 3. Execute each API schedule
        //        foreach (var schedule in schedules)
        //        {
        //            var api = schedule.Api;
        //            var store = schedule.Store;

        //            try
        //            {
        //                var channelService = _channelFactory.GetService(api.ChannelId, store);
        //                var method = channelService?.GetType().GetMethod(api.MethodName);

        //                if (method == null)
        //                {
        //                    Console.WriteLine($"Method '{api.MethodName}' not found in channel service for API '{api.ApiName}'.");
        //                    continue;
        //                }

        //                var parameters = method.GetParameters();

        //                object[] methodParams = parameters.Length switch
        //                {
        //                    0 => null,
        //                    1 => new object[] { store },
        //                    2 => new object[] { store, schedule.LastRunAt },
        //                    _ => throw new InvalidOperationException($"Method '{api.MethodName}' expects {parameters.Length} parameters, which is not supported.")
        //                };

        //                var resultTask = method.Invoke(channelService, methodParams) as Task;
        //                if (resultTask != null)
        //                {
        //                    await resultTask;

        //                    schedule.LastRunAt = now;
        //                    _context.ApiSchedules.Update(schedule);
        //                    await _context.SaveChangesAsync();
        //                }
        //                else
        //                {
        //                    Console.WriteLine($"Method '{api.MethodName}' did not return a Task as expected.");
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                Console.WriteLine($"Error invoking method '{api.MethodName}' for API '{api.ApiName}': {ex.Message}");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Scheduler failed: {ex}");
        //    }
        //}
    }
}