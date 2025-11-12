namespace EcomExpress.Model.APISchidules
{
    public class APILog
    {
        public int APILogID { get; set; }              
        public required int BatchID { get; set; }            
        public required int APIId { get; set; }                 // Foreign key to the API
        public DateTime StartTime { get; set; }       
        public DateTime EndTime { get; set; }          
        public required string Status { get; set; }            
        public required string ErrorMessage { get; set; }
        public required int RowsCount { get; set; }
    }
}
