namespace EcomExpress.Model.Order
{
    public class EditOrderDto
    {
        public int OrderId { get; set; }
        public IFormFile? IsCustomize { get; set; }
    }
}
