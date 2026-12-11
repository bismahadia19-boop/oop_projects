namespace photography_management_system_project.Booking
{
    public class BookingModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShootType { get; set; }
        public string Package { get; set; }
        public int Hours { get; set; }
        public int Bill { get; set; }

        public BookingModel(string name, string shootType, string package, int hours, int bill)
        {
            Name = name;
            ShootType = shootType;
            Package = package;
            Hours = hours;
            Bill = bill;
        }
    }
}