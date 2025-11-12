namespace EcomExpress.Model.APISchidules
{
    public class APIs
    {
        public int ApiId { get; set; }                    
        public required string ApiName { get; set; }             
        public required string ApiUrl { get; set; }                 
        public required string HttpMethod { get; set; }          
        public required string RequestBody { get; set; }          
        public string? Headers { get; set; }             
        public DateTime CreatedAt { get; set; }           
        public DateTime UpdatedAt { get; set; }           
        public string? NodeJsMethod { get; set; }          
        public required bool IncludeInSyncing { get; set; }        
        public required string SyncDbTable { get; set; } 
        public required string Description { get; set; }
    }
}
