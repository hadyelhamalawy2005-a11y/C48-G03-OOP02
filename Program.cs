using System;

namespace SmartDeliverySystem
{
    // Part 01: Theoretical Questions
    /*
    Question 1 Answer:
    ------------------
    a) Class vs Struct:
       - Class is a Reference Type (Heap), copied by reference, and supports inheritance.
       - Struct is a Value Type (Stack), copied by value, and does NOT support inheritance.

    b) Why Classes for large applications:
       - They support inheritance for reusability and complex hierarchies.
       - Passing references is faster and uses less memory than copying whole struct values.


    Question 2 Answer:
    ------------------
    a) Parent Class: Shipment.
    b) Child Class: ExpressShipment.
    c) Inherited Members: TrackingCode, Description, Weight, DeliveryFee, Destination, UpdateDeliveryFee(), PrintShipment().
    d) Why Inheritance: Eliminates duplicate code (DRY) and makes maintenance easier.
    */


    // Part 02: Practical Code
    // DeliveryAddress Struct (Kept as Value Object)
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // 1. Shipment Base Class
    public class Shipment
    {
        // Private Fields
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        // Properties
        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            protected set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        // Calculated Property
        public decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5m);
            }
        }

        // Constructors & Chaining
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Cairo", "Default Street", 1))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN-000" : trackingCode;
            this.description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            this.weight = weight > 0 ? weight : 1m;
            this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
            Destination = destination;
        }

        // Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }


    // 2. Create Three Shipment Types

    // StandardShipment Class
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

    // ExpressShipment Class
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        // Calculated property including ExtraFee
        public new decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + extraFee;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public new void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }

    // InternationalShipment Class
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }
        }

        // Calculated property including CustomsFee
        public new decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + customsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = string.IsNullOrWhiteSpace(destinationCountry) ? "Unknown" : destinationCountry;
            CustomsFee = customsFee;
        }

        public new void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }


    // 3. DeliveryCenter Class
    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments = new Shipment[20];

        public DeliveryCenter(string centerName)
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Default Center" : centerName;
        }

        // Indexers
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }

        // Methods
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\n=== Center: {CenterName} - All Shipments ===");
            bool empty = true;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine("--------------------");
                    empty = false;
                }
            }
            if (empty)
            {
                Console.WriteLine("No shipments in the center.");
            }
        }
    }


    // 5. Main Console Application
    class Program
    {
        static void Main(string[] args)
        {
            // Read DeliveryCenter name
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            // 1. Standard Shipment Input
            Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            Console.Write("TrackingCode: ");
            string code1 = Console.ReadLine();
            Console.Write("Description: ");
            string desc1 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine());
            Console.Write("DeliveryFee: ");
            decimal fee1 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city1 = Console.ReadLine();
            Console.Write("Street: ");
            string street1 = Console.ReadLine();
            Console.Write("Building Number: ");
            int bNum1 = int.Parse(Console.ReadLine());

            DeliveryAddress addr1 = new DeliveryAddress(city1, street1, bNum1);
            StandardShipment stdShipment = new StandardShipment(code1, desc1, weight1, fee1, addr1);
            center.AddShipment(stdShipment);

            // 2. Express Shipment Input
            Console.WriteLine("\n--- Enter Express Shipment Data ---");
            Console.Write("TrackingCode: ");
            string code2 = Console.ReadLine();
            Console.Write("Description: ");
            string desc2 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());
            Console.Write("DeliveryFee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city2 = Console.ReadLine();
            Console.Write("Street: ");
            string street2 = Console.ReadLine();
            Console.Write("Building Number: ");
            int bNum2 = int.Parse(Console.ReadLine());
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress addr2 = new DeliveryAddress(city2, street2, bNum2);
            ExpressShipment expShipment = new ExpressShipment(code2, desc2, weight2, fee2, addr2, extraFee);
            center.AddShipment(expShipment);

            // 3. International Shipment Input
            Console.WriteLine("\n--- Enter International Shipment Data ---");
            Console.Write("TrackingCode: ");
            string code3 = Console.ReadLine();
            Console.Write("Description: ");
            string desc3 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());
            Console.Write("DeliveryFee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city3 = Console.ReadLine();
            Console.Write("Street: ");
            string street3 = Console.ReadLine();
            Console.Write("Building Number: ");
            int bNum3 = int.Parse(Console.ReadLine());
            Console.Write("Destination Country: ");
            string country = Console.ReadLine();
            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress addr3 = new DeliveryAddress(city3, street3, bNum3);
            InternationalShipment intShipment = new InternationalShipment(code3, desc3, weight3, fee3, addr3, country, customsFee);
            center.AddShipment(intShipment);

            // Print all shipments
            center.PrintAllShipments();

            // Search for a shipment using string indexer
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment foundShipment = center[searchCode];
            if (foundShipment != null)
            {
                Console.WriteLine($"\nShipment found: {foundShipment.TrackingCode}");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment not found.");
            }

            // Remove one shipment using tracking code
            Console.Write("\nEnter a tracking code to remove: ");
            string removeCode = Console.ReadLine();
            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine($"Shipment {removeCode} removed successfully.");
            }
            else
            {
                Console.WriteLine($"Shipment {removeCode} not found for removal.");
            }

            // Print remaining shipments
            Console.WriteLine("\n--- Remaining Shipments ---");
            center.PrintAllShipments();
        }
    }
}