using System.Linq;

namespace WpfApp1
{
    public interface IRef
    {
        int ID { get; set; }
        string Name { get; set; }
    }

    public partial class CargoType : IRef
    {
    }

    public partial class City : IRef
    {
    }

    public partial class VehicleType : IRef
    {
    }

    public partial class Route
    {
        public string Title
        {
            get { return Core.DB.City.Find(FromCityID).Name + " - " + Core.DB.City.Find(ToCityID).Name + " (" + DistanceKm + " км)"; }
        }
    }

    public partial class Vehicle
    {
        public string Title
        {
            get { return VehicleType == null ? PlateNumber : PlateNumber + " (" + VehicleType.Name + ")"; }
        }
    }

    public partial class Shipment
    {
        public string Title
        {
            get { return "№" + ID + " " + Name + " (" + Client.Name + ")"; }
        }

        public int PaidAmount
        {
            get { return Payment.Sum(p => p.Amount); }
        }
    }
}
