namespace FastFood.UI.ViewModels
{
    public class OrderSummaryViewModel
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int ItemCount { get; set; }
        public int? DroneId { get; set; }

        public string StatusBadgeClass
        {
            get
            {
                return Status switch
                {
                    "Pending" => "bg-warning text-dark",
                    "Processing" => "bg-info text-dark",
                    "Delivering" => "bg-secondary",
                   
                    "Completed" => "bg-success",
                    "Cancelled" => "bg-danger",
                    _ => "bg-secondary",
                };
            }
        }
    }
}
