using System.ComponentModel.DataAnnotations;

namespace EcomExpress.Model.Common
{
    public class LookupTbl
    {
        [Key]
        public int LookUpId { get; set; }
        public string? LookUpName { get; set; }
        public string? LookUpDomain { get; set; }
        public string? LookUpDescription { get; set; }
        public string? Enabled { get; set; }
        public int? AppId { get; set; }
        public DateTime? CreatedOn { get; set; }

        public int? LookUpOrderBy { get; set; }

    }

    public class LookupTblList
    {
        public List<LookupTbl>? ProcessTypeList { get; set; }
        //public List<LookupTbl>? ProcessingList { get; set; }
        public List<LookupTbl>? ProcessStatusList { get; set; }
        public List<LookupTbl>? ActionCodeList { get; set; }
        public List<LookupTbl>? AlarmLevelList { get; set; }

    }

}
