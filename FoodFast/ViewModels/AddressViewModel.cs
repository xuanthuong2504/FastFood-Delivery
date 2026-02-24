namespace FastFood.UI.ViewModels
{
    public class AddressViewModel
    {
        public int Id { get; set; }
        public string ReceiverName { get; set; }
        public string Phonenumber { get; set; }
        public string FullAddress { get; set; }
        public string Location { get; set; }
        public bool IsDefault { get; set; }
        public double? Latitude { get; set; } // tọa độ GPS
        public double? Longitude { get; set; }
    }
}
