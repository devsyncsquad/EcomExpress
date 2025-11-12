namespace EcomExpress.Model.APISchidules
{
    public class ApiSchedule
    {
        public int ScheduleId { get; set; }            
        public required int ApiId { get; set; }                  
        public required string Frequency { get; set; }         
        public required int IntervalMinutes { get; set; }      
        public DateTime StartTime { get; set; }          
        public DateTime EndTime { get; set; }          
        public DateTime? LastRunAt { get; set; }      
        public DateTime CreatedAt { get; set; }        
        public DateTime UpdatedAt { get; set; }         
        public required string Description { get; set; }       
        public required int ApiRunByOrder { get; set; }          
        public required int AppId { get; set; }                  
        public required string Enable { get; set; }          
        public required string InProgress { get; set; }        
        public DateTime? ProgressStartTime { get; set; }
    }
}
