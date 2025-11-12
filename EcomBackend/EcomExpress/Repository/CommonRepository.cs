
using EcomExpress.ApiServices;
using EcomExpress.Data;
using Microsoft.AspNetCore.Mvc;



namespace EcomExpress.Repository
{
    public class CommonRepository : ICommonService
    {
        private ApplicationDbContext _context;

        public CommonRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //public ServiceResponse<List<LookUpAlert>> GetAllLookUpAlert()
        //{
        //    var data = _context.LookUpAlert.Where(x => x.Enabled == "Y").OrderBy(x=>x.ShowInOrder).ToList();

        //    return new ServiceResponse<List<LookUpAlert>>()
        //    {
        //        Message = data.Count > 0 ? "Look ups retreived successfully" : "No look up found",
        //        Result = data,
        //        Success = data.Count > 0 ? true : false
        //    };
        //}

        //public List<ParentCompany> GetHierarchy(int userId)
        //{
        //    var parentCompanies = _context.VUserCompany
        //        .Where(x => x.UserId == userId)
        //        .GroupBy(c => new { c.ParentId, c.ParentName, c.UserId })
        //        .Select(g => new ParentCompany
        //        {
        //            ParentId = g.Key.ParentId,
        //            ParentName = g.Key.ParentName,
        //            ChildCompanies = _context.VUserCompany
        //                .Where(c => c.ParentId == g.Key.ParentId && c.UserId == userId)
        //                .Select(cc => new ChildCompany
        //                {
        //                    CompanyId = cc.CompanyId,
        //                    Name = cc.Name,
        //                    UserId = cc.UserId,
        //                    Vehicles = _context.VVehicleList
        //                        .Where(v => v.CompanyName == cc.Name)
        //                        .Select(v => new VehicleList()
        //                        {
        //                            CompanyName = v.CompanyName,
        //                            LicenseNum = v.LicenseNum,
        //                            DeviceNum = v.DeviceNum
        //                        }).ToList()
        //                }).ToList()
        //        }).ToList();




        //    return parentCompanies;
        //}


        //[HttpGet("GetLookUpList")]
        //public ServiceResponse<List<LookupTblList>> GetLookUpList(int? appId)
        //{
        //    var processStatusList = _context.LookupTbl
        //        .Where(x => x.LookUpDomain == "ProcessStatus" && x.AppId == appId && x.Enabled == "Y").ToList();

        //    var processTypeList = _context.LookupTbl
        //        .Where(x => x.LookUpDomain == "ProcessType" && x.AppId == appId && x.Enabled == "Y").ToList();

        //    var actionCodeList = _context.LookupTbl
        //        .Where(x => x.LookUpDomain == "ActionCode" && x.AppId == appId && x.Enabled == "Y").OrderBy(x => x.LookUpOrderBy).ToList();

        //    var alarmLevelList = _context.LookupTbl
        //        .Where(x => x.LookUpDomain == "AlarmLevel" && x.AppId == appId && x.Enabled == "Y").ToList();

        //    return new ServiceResponse<List<LookupTblList>>()
        //    {
        //        Message = "",
        //        Result = new List<LookupTblList>()
        //        {
        //            new LookupTblList(){
        //                ProcessStatusList = processStatusList,
        //                ProcessTypeList = processTypeList,
        //                ActionCodeList = actionCodeList,
        //                AlarmLevelList=alarmLevelList


        //            }
        //        },
        //        Success = true
        //    };

        //}


    }
}

