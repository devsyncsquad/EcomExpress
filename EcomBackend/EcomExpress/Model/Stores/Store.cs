namespace EcomExpress.Model.Stores
{
    public class Store
    {
        public int StoreId { get; set; }
        public required string StoreName { get; set; }
        public required string Marketplace { get; set; }
        public string? RefreshToken { get; set; }
        public string? LAWClientId { get; set; }
        public string? LAWClientSecretId { get; set; }
        public string? AwsAccessKey { get; set; }
        public string? AwsSecretKey { get; set; }
        public string? AwsRoleArn { get; set; }
        public required string StoreStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? BaseUrl { get; set; }
        public string? SandBoxUrl { get; set; }
        public int? ChannelId { get; set; }
        public int? ClientId { get; set; }
    }
}
