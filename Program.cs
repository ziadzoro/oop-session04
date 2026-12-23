using System;
using System.Collections.Generic;
using System.Globalization;

namespace SmartDeliverySystem
{
    public enum ShipmentStatus
    {
        Ready,
        OutForDelivery,
        Delivered
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public class DeliveryAddress
    {
        private string _street;
        private string _city;
        private string _country;

        public string Street
        {
            get { return _street; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Street cannot be empty.");
                _street = value;
            }
        }

        public string City
        {
            get { return _city; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("City cannot be empty.");
                _city = value;
            }
        }

        public string Country
        {
            get { return _country; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Country cannot be empty.");
                _country = value;
            }
        }

        public DeliveryAddress(string street, string city, string country)
        {
            Street = street;
            City = city;
            Country = country;
        }

        public override string ToString()
        {
            return Street + ", " + City + ", " + Country;
        }
    }

    public abstract class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;

        public string TrackingCode
        {
            get { return _trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return _destination; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Destination cannot be null.");
                _destination = value;
            }
        }

        public ShipmentStatus Status { get; set; }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination,
                           ShipmentStatus status)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            Status = status;
        }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        protected string BuildTrackingStatus()
        {
            switch (Status)
            {
                case ShipmentStatus.Ready:
                    return "Shipment " + TrackingCode + " is Ready.";
                case ShipmentStatus.OutForDelivery:
                    return "Shipment " + TrackingCode + " is Out for Delivery.";
                default:
                    return "Shipment " + TrackingCode + " has been Delivered.";
            }
        }
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal RatePerKg = 30m;

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination,
                                ShipmentStatus status)
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * RatePerKg; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Estimated Cost: " + EstimatedCost.ToString("0.##", CultureInfo.InvariantCulture) + " EGP");
            Console.WriteLine();
        }

        public string GetTrackingStatus()
        {
            return BuildTrackingStatus();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal RatePerKg = 30m;
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination,
                               ShipmentStatus status, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ExtraFee + Weight * RatePerKg; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Extra Fee     : " + ExtraFee.ToString("0.##", CultureInfo.InvariantCulture) + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost.ToString("0.##", CultureInfo.InvariantCulture) + " EGP");
            Console.WriteLine();
        }

        public string GetTrackingStatus()
        {
            return BuildTrackingStatus();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal RatePerKg = 30m;
        private decimal _customsFee;

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        public string DestinationCountry
        {
            get { return Destination.Country; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     ShipmentStatus status, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, status)
        {
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + CustomsFee + Weight * RatePerKg; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Estimated Cost : " + EstimatedCost.ToString("0.##", CultureInfo.InvariantCulture) + " EGP");
            Console.WriteLine();
        }

        public string GetTrackingStatus()
        {
            return BuildTrackingStatus();
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name;
            if (shipment is StandardShipment)
                name = "Standard Shipment Insurance      : ";
            else if (shipment is ExpressShipment)
                name = "Express Shipment Insurance       : ";
            else
                name = "International Shipment Insurance : ";

            Console.WriteLine(name + shipment.CalculateInsurance().ToString("F2", CultureInfo.InvariantCulture) + " EGP");
        }
    }

    public class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException("shipment");
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            for (int i = 0; i < _shipments.Count; i++)
            {
                _shipments[i].PrintShipment();
                if (i < _shipments.Count - 1)
                    Console.WriteLine("------------------------------------------");
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            foreach (Shipment s in _shipments)
            {
                ITrackable t = s as ITrackable;
                if (t != null)
                    DeliveryReport.PrintShipment(t);
            }
        }

        public void PrintInsuranceCosts()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            foreach (Shipment s in _shipments)
            {
                IInsurable i = s as IInsurable;
                if (i != null)
                    DeliveryReport.PrintInsurance(i);
            }
        }
    }

    public class Program
    {
        private static string ReadText(string label)
        {
            while (true)
            {
                Console.Write(label);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Value cannot be empty. Try again.");
            }
        }

        private static decimal ReadDecimal(string label, bool mustBePositive)
        {
            while (true)
            {
                Console.Write(label);
                string input = Console.ReadLine();
                decimal value;
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                {
                    if (mustBePositive && value <= 0)
                        Console.WriteLine("Value must be greater than zero. Try again.");
                    else if (!mustBePositive && value < 0)
                        Console.WriteLine("Value cannot be negative. Try again.");
                    else
                        return value;
                }
                else
                {
                    Console.WriteLine("Invalid number. Try again.");
                }
            }
        }

        private static ShipmentStatus ReadStatus()
        {
            while (true)
            {
                Console.WriteLine("Status: 1) Ready  2) Out for Delivery  3) Delivered");
                Console.Write("Choose (1-3): ");
                string input = Console.ReadLine();
                if (input == "1") return ShipmentStatus.Ready;
                if (input == "2") return ShipmentStatus.OutForDelivery;
                if (input == "3") return ShipmentStatus.Delivered;
                Console.WriteLine("Invalid choice. Try again.");
            }
        }

        private static DeliveryAddress ReadAddress(bool askCountry)
        {
            string street = ReadText("Street: ");
            string city = ReadText("City: ");
            string country = askCountry ? ReadText("Country: ") : "Egypt";
            return new DeliveryAddress(street, city, country);
        }

        private static StandardShipment ReadStandard()
        {
            Console.WriteLine();
            Console.WriteLine("--- Standard Shipment ---");
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight (kg): ", true);
            decimal fee = ReadDecimal("Delivery Fee (EGP): ", false);
            DeliveryAddress address = ReadAddress(false);
            ShipmentStatus status = ReadStatus();
            return new StandardShipment(code, description, weight, fee, address, status);
        }

        private static ExpressShipment ReadExpress()
        {
            Console.WriteLine();
            Console.WriteLine("--- Express Shipment ---");
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight (kg): ", true);
            decimal fee = ReadDecimal("Delivery Fee (EGP): ", false);
            decimal extra = ReadDecimal("Extra Fee (EGP): ", false);
            DeliveryAddress address = ReadAddress(false);
            ShipmentStatus status = ReadStatus();
            return new ExpressShipment(code, description, weight, fee, address, status, extra);
        }

        private static InternationalShipment ReadInternational()
        {
            Console.WriteLine();
            Console.WriteLine("--- International Shipment ---");
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight (kg): ", true);
            decimal fee = ReadDecimal("Delivery Fee (EGP): ", false);
            decimal customs = ReadDecimal("Customs Fee (EGP): ", false);
            DeliveryAddress address = ReadAddress(true);
            ShipmentStatus status = ReadStatus();
            return new InternationalShipment(code, description, weight, fee, address, status, customs);
        }

        public static void Main()
        {
            StandardShipment standard = ReadStandard();
            ExpressShipment express = ReadExpress();
            InternationalShipment international = ReadInternational();

            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine();
            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintInsuranceCosts();

            Console.WriteLine("==========================================");
            Console.WriteLine("Using ITrackable[]");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
                DeliveryReport.PrintShipment(t);

            Console.WriteLine("==========================================");
            Console.WriteLine("Using IInsurable[]");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
                DeliveryReport.PrintInsurance(i);

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}
