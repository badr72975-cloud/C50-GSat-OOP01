namespace Assiment1_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // create new version of variable and original version donot change because the struct is value type

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            // create new referance is look at the same object and any canges modifired in two object because class is reference type
            #endregion
            #region Question2
            //a) a) Identify at least three problems with this design from an encapsulation perspective.
            //1-not validation
            //2-eny change work mistake in code
            //3-i cannot use set only or get only
            //4-no control over read or write

            //b) b) How can private fields and public properties improve this design?
            // use access modifier as private 
            // use set snd get to change at the field.
            // use property
            #endregion

            #region part02
            DeliveryCenter  center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++) 
            { 
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.WriteLine("Tracking Code :");
                string code = Console.ReadLine()??"";

                Console.WriteLine("Description :");
                string description = Console.ReadLine() ?? "";

                double weight;
                Console.WriteLine("Weight :");
                while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
                    Console.WriteLine("try again");

                decimal fee;
                Console.WriteLine("inter Delivery Fee");
                while (!decimal.TryParse(Console.ReadLine(), out fee) || fee <= 0)
                    Console.WriteLine("try again ");

                Console.WriteLine("Enter city ");
                string city = Console.ReadLine() ?? "";

                Console.WriteLine("Enter Street ");
                string street = Console.ReadLine() ?? "";

                int building;
                while(!int.TryParse(Console.ReadLine(),out building) || building <= 0)
                    Console.WriteLine("try again ");


                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code,description,weight,fee,address);
                if (center.AddShipment(shipment))
                    Console.WriteLine("successfully");
                else
                    Console.WriteLine("delivery center full");


            }
            Console.WriteLine("              all shipment                 ");
            for(int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment found = center[searchCode];

            if (found.TrackingCode != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} :: {found.Description}");
            else
                Console.WriteLine("Shipment not found.");




            DeliveryAddress deliveryAddress1 = new DeliveryAddress("Bani suif ","salah salem",15);
          

            DeliveryAddress deliveryAddress2 = deliveryAddress1;
            deliveryAddress2.BuildingNumber = 1;
            Console.WriteLine($"original:   {deliveryAddress1}");

            Console.WriteLine($"copy::   {deliveryAddress2}");

            Console.WriteLine("-----------------");
            DeliveryCenter deliveryCenter = new DeliveryCenter();





            #endregion
        }
    }
}
