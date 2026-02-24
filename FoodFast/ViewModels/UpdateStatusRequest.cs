namespace FastFood.UI.ViewModels
{
    public class UpdateStatusRequest
    {
        public int OrderId { get; set; }
        public string NewStatus { get; set; }
    }
}
