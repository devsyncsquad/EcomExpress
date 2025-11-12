namespace EcomExpress.Model
{
    public class ServiceResponse<T>
    {
        public T Result { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
        public int TotalRecords { get; internal set; }
        public int PageNumber { get; internal set; }
        public int PageSize { get; internal set; }
    }
}
