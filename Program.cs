using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Net;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Threading.Channels;
using static AssignmentOOP1.Program;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssignmentOOP1
{
    internal class Program
    {
        // Question 1
        //public struct DeliveryAddress
        //{
        //    public string City;
        //    public string Street;
        //}
        //public class Customer
        //{
        //    public string Name;
        //}

        // Question 2

        //public struct Shipment
        //{
        //    public string Description;
        //    public double Weight;
        //    public decimal DeliveryFee;
        //}

        //solution for Question 2
        //public struct Shipment
        //{
        // Private fields protect the data from direct access
        //private string description;
        //private double weight;
        //private decimal deliveryFee;
        //public string Description // Public properties provide controlled access to the fields & allow for validation to be added 
        //{
        //    get { return description; }  
        //    set { description = value; }
        //}
        //public double Weight
        //{
        //    get { return weight; }
        //set // Validation can be added inside the properties
        //{
        //    if (value < 0)
        //            {
        //                Console.WriteLine("Weight cannot be negative");
        //            }
        //            else
        //            {
        //                weight = value;
        //            }
        //        }
        //    }
        //    public decimal DeliveryFee
        //    {
        //        get { return deliveryFee; }
        //        set { deliveryFee = value; }
        //    }
        //}



        // Practical : Smart Delivery Management System



        #region DeliveryAddress Struct

        //1. Create a DeliveryAddress struct with :
        //• City of type string.
        //• Street of type string.
        //• BuildingNumber of type int.
        //• A constructor that initializes all fields.
        //• A GetFullAddress() method that returns the complete address as one string.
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
                return City + ", " + Street + ", Building " + BuildingNumber;
            }
        }

        #endregion

        #region Shipment Struct Practical 2

        //2.Ceate a Shipment struct
        public struct Shipment
        {

            //The struct should contain the following private fields:
            //● TrackingCode
            //● Description
            //● Weight
            //● DeliveryFee
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            //It should also contain a public property:
            //● Destination(DeliveryAddress)
            //● Destination: public read/write property.
            public DeliveryAddress Destination { get; set; }

            // Apply proper encapsulation using public properties with the following validation rules: ● If an invalid value is assigned, keep the previous valid value.
            // Add the following properties:
            public string TrackingCode
            {
                get
                {
                    return trackingCode;
                }
                // ● TrackingCode: read-only from outside the struct.
                private set
                {
                    // ● TrackingCode cannot be null, empty, or whitespace.
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        trackingCode = value;
                    }
                }
            }

            public string Description
            {
                // ● Description: read/write property with validation.
                get
                {
                    return description;
                }
                set
                {
                    // ● Description cannot be null, empty, or whitespace.
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        description = value;
                    }
                }
            }

            public double Weight
            {
                // ● Weight: read/write property with validation.
                get
                {
                    return weight;
                }
                set
                {
                    // ● Weight must be greater than 0.
                    if (value > 0)
                    {
                        weight = value;
                    }
                }
            }

            public decimal DeliveryFee
            {
                //● DeliveryFee: public getter and private setter.
                get
                {
                    return deliveryFee;
                }
                private set
                {
                    // ● DeliveryFee must be greater than 0.
                    if (value > 0)
                    {
                        deliveryFee = value;
                    }
                }
            }
            public decimal EstimatedCost
            {
                // ● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
                // The EstimatedCost value must be calculated when requested and must not be stored in a separate field
                get
                {
                    return DeliveryFee + ((decimal)Weight * 5);
                }
            }

        #endregion

            #region constructor overloading Practical 3

            //• The first constructor receives only trackingCode.
            //• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a default destination.
            public Shipment(string trackingCode)
            {
                this.trackingCode = "";
                description = "Unknown";
                weight = 1;
                deliveryFee = 50;
                Destination = new DeliveryAddress("Unknown", "Unknown", 0);

                TrackingCode = trackingCode;
            }

            //• The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
            //• Each constructor must initialize the object with valid data.
            public Shipment(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                this.trackingCode = "";
                this.description = "Unknown";
                this.weight = 1;
                this.deliveryFee = 50;
                Destination = destination;

                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
            }
            #endregion

            #region Shipment Methods
            // Add the following methods to Shipment:
            //• UpdateDeliveryFee(decimal newFee) : updates the fee only when newFee is greater than 0.
            //• PrintShipment() : prints all shipment information, including the estimated cost.
            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                {
                    DeliveryFee = newFee;
                }
            }
            public void PrintShipment()
            {
                Console.WriteLine("Tracking Code  : " + TrackingCode);
                Console.WriteLine("Description    : " + Description);
                Console.WriteLine("Weight         : " + Weight);
                Console.WriteLine("Delivery Fee   : " + DeliveryFee);
                Console.WriteLine("Destination    : " + Destination.GetFullAddress());
                Console.WriteLine("Estimated Cost : " + EstimatedCost);
            }
            #endregion
        }

        #region DeliveryCenter Struct Practical 5
        //5. Create a DeliveryCenter struct
        //Note : For this assignment, implement DeliveryCenter as a struct. In the next assignment, after
        //learning Classes and Inheritance, you will refactor it into a class.

        public struct DeliveryCenter
        {
            private Shipment[] shipments;
            public DeliveryCenter()
            {
                //The DeliveryCenter struct should store up to 10 shipments using a private Shipment[] array.
                shipments = new Shipment[10];
            }

            // Add an integer indexer:
            //● Returns the shipment at the given position.
            //● Allows replacing a shipment.
            //● If the index is invalid, the getter returns default.
            //● If the index is invalid while setting, do nothing.
            public Shipment this[int index]
            {
                get
                {
                    if (index >= 0 && index < shipments.Length)
                    {
                        return shipments[index];
                    }
                    return default;
                }
                set
                {
                    if (index >= 0 && index < shipments.Length)
                    {
                        shipments[index] = value;
                    }
                }
            }

            // Add a string indexer:
            //● Returns the first shipment with the matching tracking code.
            //● Returns default if no matching shipment is found.
            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < shipments.Length; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                        {
                            return shipments[i];
                        }
                    }
                    return default;
                }
            }

            // Add Method named AddShipment:
            //● Adds the shipment to the first available position.
            //● Returns true if the shipment was added successfully.
            //● Returns false if the delivery center is full
            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (string.IsNullOrEmpty(shipments[i].TrackingCode))
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }
        }

        #endregion
        static void Main(string[] args)
        {
            #region Question 1
            Console.WriteLine("** Question 1 **");
            // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //DeliveryAddress address1 = new DeliveryAddress();

            //address1.City = "Cairo";
            //address1.Street = "Main Street";

            //DeliveryAddress address2 = address1;

            //address2.City = "Alexandria"; // Modifying the copied variable does not affect the original variable
            //address2.Street = "Second Street";

            //Console.WriteLine("a :");
            //Console.WriteLine("Original Copy : ");
            //Console.WriteLine("Address 1 City: " + address1.City);
            //Console.WriteLine("Address 1 Street: " + address1.Street);
            //Console.WriteLine("\nModified Copy : ");
            //Console.WriteLine("Address 2 City: " + address2.City);
            //Console.WriteLine("Address 2 Street: " + address2.Street);

            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //Customer customer1 = new Customer();

            //customer1.Name = "Menna";

            //Customer customer2 = customer1;

            //customer2.Name = "Ahmed"; // Modifying the object through one variable affects the other variable ,because customer class is a reference type not struct

            //Console.WriteLine("\nb :");
            //Console.WriteLine("Original Copy : ");
            //Console.WriteLine("Customer 1 Name: " + customer1.Name);
            //Console.WriteLine("\nModified Copy : ");
            //Console.WriteLine("Customer 2 Name: " + customer2.Name);
            #endregion

            #region Question 2
            Console.WriteLine("\n** Question 2 **");
            // a) Identify at least three problems with this design from an encapsulation perspective.
            //Console.WriteLine("a :");
            //Console.WriteLine("1. The fields are public, so they can be changed directly from outside the struct.");
            //Console.WriteLine("2. There is no validation on the values being assigned, So any value can be assigned to Weight or DeliveryFee, even an invalid one (like a negative number).");
            //Console.WriteLine("3. The internal data is not protected.");

            // b) How can private fields and public properties improve this design?

            //Console.WriteLine("\nb :");
            //Console.WriteLine("1. Private fields protect the data from direct access, so they can only be changed through the public properties.");
            //Console.WriteLine("2. Public properties provide controlled access to the fields, allowing for validation to be added ");

            //Console.WriteLine("\nTest :");
            //Shipment shipment = new Shipment();

            //shipment.Description = "Test set & get";
            //shipment.Weight = 10.5;
            //shipment.DeliveryFee = 50;

            //Console.WriteLine("Description: " + shipment.Description);
            //Console.WriteLine("Weight: " + shipment.Weight);
            //Console.WriteLine("Delivery Fee: " + shipment.DeliveryFee);
            #endregion

            #region Practical 1
            // Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that the original did not change.

            Console.WriteLine("\n** Practical 1 **");

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Main Street", 10);

            DeliveryAddress address2 = address1;

            address2.City = "Alexandria";
            address2.Street = "Second Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine();

            Console.WriteLine("Copied Address:");
            Console.WriteLine(address2.GetFullAddress());

            #endregion

            #region Practical 4

            Console.WriteLine("\n** Practical 4 **");

            DeliveryAddress shipmentAddress =
                new DeliveryAddress("Cairo", "Nasr City", 15);

            Shipment shipment1 = new Shipment(
                "TR001",
                "Laptop",
                2.5,
                50,
                shipmentAddress
            );

            shipment1.PrintShipment();

            #endregion

            #region Practical 6

            Console.WriteLine("\n** Practical 6 **");
            //6.In Main, build a Console Application that does the following:
            //a) Create a DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter();

            //b) Read data for three shipments from the user.

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("\nEnter Shipment " + (i + 1) + " Information");

                Console.Write("Enter Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Enter Description: ");
                string description = Console.ReadLine();

                double weight;
                do
                {
                    Console.Write("Enter Weight: ");
                }
                while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0);

                decimal deliveryFee;
                do
                {
                    Console.Write("Enter Delivery Fee: ");
                }
                while (!decimal.TryParse(Console.ReadLine(), out deliveryFee) || deliveryFee <= 0);

                Console.Write("Enter City: ");
                string city = Console.ReadLine();

                Console.Write("Enter Street: ");
                string street = Console.ReadLine();

                int buildingNumber;
                do
                {
                    Console.Write("Enter Building Number: ");
                }
                while (!int.TryParse(Console.ReadLine(), out buildingNumber));


                DeliveryAddress destination =
                    new DeliveryAddress(city, street, buildingNumber);

                // c) Create each Shipment and add it to the DeliveryCenter.
                Shipment shipment = new Shipment(
        trackingCode,
        description,
        weight,
        deliveryFee,
        destination
    );

                center.AddShipment(shipment);

                Console.WriteLine("Shipment added successfully.");
            }

            // d) Print the three shipments using the integer indexer.
            Console.WriteLine("\n--- All Shipments");

            Console.WriteLine("\nShipment 1:");
            center[0].PrintShipment();

            Console.WriteLine("\nShipment 2:");
            center[1].PrintShipment();

            Console.WriteLine("\nShipment 3:");
            center[2].PrintShipment();

            // e) Ask the user to enter a tracking code.
            Console.WriteLine("\n--- Tracking Code");
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchTrackingCode = Console.ReadLine();

            // f) Search using string indexer
            Shipment searchedShipment = center[searchTrackingCode];

            // g) Print the shipment if found; otherwise print:Shipment not found.
            if (!string.IsNullOrEmpty(searchedShipment.TrackingCode))
            {
                Console.WriteLine("Shipment found :");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            //h) Demonstrate the DeliveryAddress struct copy behavior.
            Console.WriteLine("\n--- Struct Copy Test ---");

            DeliveryAddress address11 =
    new DeliveryAddress("Cairo", "Main Street", 10);

            DeliveryAddress address22 = address1;

            address2.City = "Alexandria";
            address2.Street = "Second Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("\nOriginal Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine("\nAddress:");
            Console.WriteLine(address2.GetFullAddress());

        }

            #endregion
    }

}
