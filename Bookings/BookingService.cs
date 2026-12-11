using System.Collections.Generic;

namespace photography_management_system_project.Booking
{
    // Saara logic yahan: bill, sorting, revenue, discount wagera
    public class BookingService
    {
        private BookingRepo repo;

        public BookingService(BookingRepo repo)
        {
            this.repo = repo;  
        }

        public int CalculateBill(string package, int hours)
        {
            if (package == "Basic")
                return hours * 1000;
            else if (package == "Elite")
                return hours * 2000;
            else
                return hours * 3000;
        }

        public List<BookingModel> GetAll()
        {
            return repo.GetAll();
        }

        public List<BookingModel> Search(string name)
        {
            return repo.FindByName(name);
        }

        public void AddBooking(string name, string shoot, string package, int hours)
        {
            int bill = CalculateBill(package, hours);
            repo.Add(new BookingModel(name, shoot, package, hours, bill));
        }

        public bool UpdateBooking(string oldName, string newName, string shoot, string package, int hours)
        {
            List<BookingModel> found = repo.FindByName(oldName);
            if (found.Count == 0)
                return false;

            foreach (BookingModel b in found)
            {
                b.Name = newName;
                b.ShootType = shoot;
                b.Package = package;
                b.Hours = hours;
                b.Bill = CalculateBill(package, hours);
                repo.Update(b); // DB CHANGE: change database mein save karo
            }
            return true;
        }

        public bool DeleteBooking(string name)
        {
            List<BookingModel> found = repo.FindByName(name);
            if (found.Count == 0)
                return false;

            repo.Remove(found[0]); // original ki tarah pehla record delete
            return true;
        }

        // bubble sort: bill kam se zyada
        // DB CHANGE: database se list lekar sort karte hain aur sorted list return karte hain
        public List<BookingModel> SortByBill()
        {
            List<BookingModel> list = repo.GetAll();
            for (int i = 0; i < list.Count; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j].Bill > list[j + 1].Bill)
                    {
                        BookingModel temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
            return list;
        }

        public int TotalRevenue()
        {
            int total = 0;
            foreach (BookingModel b in repo.GetAll())
                total = total + b.Bill;
            return total;
        }

        public BookingModel Highest()
        {
            List<BookingModel> list = repo.GetAll();
            if (list.Count == 0) return null;

            BookingModel max = list[0];
            foreach (BookingModel b in list)
            {
                if (b.Bill > max.Bill)
                    max = b;
            }
            return max;
        }

        public BookingModel Lowest()
        {
            List<BookingModel> list = repo.GetAll();
            if (list.Count == 0) return null;

            BookingModel min = list[0];
            foreach (BookingModel b in list)
            {
                if (b.Bill < min.Bill)
                    min = b;
            }
            return min;
        }

        public int Average()
        {
            int count = repo.GetAll().Count;
            if (count == 0) return 0;
            return TotalRevenue() / count;
        }

        // discount: bill 4000 se zyada ho to 5% off. true = lag gaya
        public bool ApplyDiscount(BookingModel b)
        {
            if (b.Bill > 4000)
            {
                b.Bill = b.Bill * 95 / 100;
                repo.Update(b); // DB CHANGE: naya bill database mein save karo
                return true;
            }
            return false;
        }
    }
}
