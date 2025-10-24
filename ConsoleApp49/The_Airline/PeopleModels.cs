using System;

namespace AirlineManagementSystem
{
    namespace The_Airline
    {
        public interface IFlightOperation
        {
            void PerformTask();
        }

        //  * 1.التجريد  فئة مجردة (Abstract Class) *
        public abstract class Person : IFlightOperation
        {
            private readonly int _id;
            private string _userName;

            public int ID => _id;
            public string UserName
            {
                get { return _userName; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        _userName = value;
                    }
                    else
                    {
                        Console.WriteLine("Warning: Username cannot be empty. Setting to 'Unknown'.");
                        _userName = "Unknown";
                    }
                }
            }
            public int Age { get; set; }
            public DateTime TimeOfJoining { get; }

            protected Person(string name, int id, int age)
            {
                if (id <= 0) throw new ArgumentException("ID must be positive.");
                // لاحظ أننا نفترض وجود Validator في ملف آخر
                if (!Validator.IsValidAge(age)) throw new ArgumentException("Invalid age provided.");

                _id = id;
                UserName = name;
                Age = age;
                TimeOfJoining = DateTime.Now;
            }

            public virtual void DisplayInfo()
            {
                Console.WriteLine($"ID: {ID}, Username: {UserName}, Age: {Age}, Joined: {TimeOfJoining:yyyy-MM-dd HH:mm:ss}");
            }

            public abstract void PerformTask();
        }

        // * 2. الوراثة فئة "Passenger" التي ترث من "Person" *
        public class Passenger : Person
        {
            public string SeatNumber { get; private set; }
            public string VotedMeal { get; private set; }

            public static int TotalPassengers { get; private set; }

            public Passenger(string name, int id, int age) : base(name, id, age)
            {
                SeatNumber = "Not Assigned";
                TotalPassengers++;
            }

            public void AssignSeat(string seat)
            {
                if (!string.IsNullOrWhiteSpace(seat))
                {
                    SeatNumber = seat.Trim().ToUpper();
                    Console.WriteLine($"Seat {SeatNumber} has been assigned to passenger {UserName}.");
                }
                else
                {
                    Console.WriteLine("Error: Seat number cannot be empty.");
                }
            }

            public void VoteForMeal()
            {
                Console.WriteLine("\n--- Meal Voting System ---");
                Console.WriteLine("Available meals:");
                Console.WriteLine("1 - Chicken with Rice");
                Console.WriteLine("2 - Fish with Vegetables");
                Console.WriteLine("3 - Vegetarian Pasta");
                Console.WriteLine("4 - Beef Steak with Potatoes");
                Console.WriteLine("5 - Special Meal (Specify)");

                Console.Write("Choose your meal (1-5): ");
                string mealChoice = Console.ReadLine();

                switch (mealChoice)
                {
                    case "1":
                        VotedMeal = "Chicken with Rice";
                        break;
                    case "2":
                        VotedMeal = "Fish with Vegetables";
                        break;
                    case "3":
                        VotedMeal = "Vegetarian Pasta";
                        break;
                    case "4":
                        VotedMeal = "Beef Steak with Potatoes";
                        break;
                    case "5":
                        Console.Write("Enter your special meal request: ");
                        string specialMeal = Console.ReadLine();
                        VotedMeal = string.IsNullOrWhiteSpace(specialMeal) ? "Special Meal" : specialMeal;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. No meal selected.");
                        return;
                }

                Console.WriteLine($"✅ Thank you {UserName} for voting for '{VotedMeal}'!");
            }

            public void DisplayPassengerDetails()
            {
                Console.WriteLine($"\n=== Passenger Details ===");
                Console.WriteLine($"Name: {UserName}");
                Console.WriteLine($"ID: {ID}");
                Console.WriteLine($"Seat: {SeatNumber}");
                Console.WriteLine($"Preferred Meal: {VotedMeal ?? "Not selected"}");
                Console.WriteLine($"Age: {Age}");
                Console.WriteLine($"Member Since: {TimeOfJoining:yyyy-MM-dd}");
            }

            public void DisplayFlightSchedule()
            {
                Console.WriteLine("\n=== Today's Flights ===");
                Console.WriteLine("SA286 - Riyadh - 10:00 AM - Gate A1");
                Console.WriteLine("BA125 - London - 02:30 PM - Gate B2");
                Console.WriteLine("EK550 - Dubai - 09:00 PM - Gate C3");
                Console.WriteLine("QR701 - Doha - 11:45 AM - Gate A3");
                Console.WriteLine("TK815 - Istanbul - 04:15 PM - Gate B1");
            }

            public override void PerformTask()
            {
                Console.WriteLine($"Passenger {UserName} is boarding the flight.");
            }

            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"Role: Passenger, Seat: {SeatNumber}, Voted Meal: {VotedMeal ?? "None"}");
            }
        }

        //  ** 2. الوراثة: فئة "Pilot" التي ترث من "Person" **
        public class Pilot : Person
        {
            public string LicenseId { get; }
            public string CurrentFlight { get; set; }

            public Pilot(string name, int id, int age, string licenseId) : base(name, id, age)
            {
                if (string.IsNullOrWhiteSpace(licenseId)) throw new ArgumentException("License ID cannot be empty.");
                LicenseId = licenseId;
            }

            public override void PerformTask()
            {
                Console.WriteLine($"Pilot {UserName} is performing pre-flight checks.");
            }

            public void PerformAircraftInspection()
            {
                Console.WriteLine($"\n--- Aircraft Inspection by Pilot {UserName} ---");
                Console.WriteLine(" Checking engines... OK");
                Console.WriteLine(" Checking fuel levels... OK");
                Console.WriteLine(" Checking navigation systems... OK");
                Console.WriteLine(" Checking safety equipment... OK");
                Console.WriteLine(" Aircraft inspection completed successfully!");
            }

            public void AddPassenger(Airline airline)
            {
                Console.WriteLine("\n--- Adding New Passenger ---");
                int passengerId = ReadIntInput("Enter the passenger's ID: ");
                string passengerName = ReadStringInput("Enter the passenger's name: ");
                int passengerAge = ReadIntInput("Enter the passenger's age: ", Validator.IsValidAge);

                if (passengerId == -1 || passengerAge == -1)
                {
                    Console.WriteLine("Operation cancelled due to invalid input.");
                    return;
                }

                try
                {
                    var passenger = new Passenger(passengerName, passengerId, passengerAge);
                    airline.AddPerson(passenger);

                    string seat = ReadStringInput("Enter the passenger's desired seat (e.g., 14A): ");
                    if (!string.IsNullOrWhiteSpace(seat))
                    {
                        passenger.AssignSeat(seat);
                    }
                    else
                    {
                        Console.WriteLine("Seat assignment skipped. Seat remains 'Not Assigned'.");
                    }

                    Console.Write("Do you want to vote for a meal now? (y/n): ");
                    string voteChoice = Console.ReadLine()?.ToLower();
                    if (voteChoice == "y" || voteChoice == "yes")
                    {
                        passenger.VoteForMeal();
                    }

                    Console.WriteLine($" Passenger '{passengerName}' has been added successfully.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error adding passenger: {ex.Message}");
                }
            }

            private string ReadStringInput(string prompt)
            {
                Console.Write(prompt);
                return Console.ReadLine();
            }

            private int ReadIntInput(string prompt, Func<int, bool> validator = null)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    if (validator == null || validator(result))
                    {
                        return result;
                    }
                    else
                    {
                        Console.WriteLine("Input failed validation.");
                        return -1;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input: Please enter a number.");
                    return -1;
                }
            }

            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"Role: Pilot, License ID: {LicenseId}, Current Flight: {CurrentFlight ?? "None"}");
            }
        }

        // 2. الوراثة: فئة "AirlineManager" التي ترث من "Person"
        public class AirlineManager : Person
        {
            public AirlineManager(string name, int id, int age) : base(name, id, age) { }

            public override void PerformTask()
            {
                Console.WriteLine($"Manager {UserName} is overseeing airline operations.");
            }

            public void DisplayCompanyReport()
            {
                Console.WriteLine($"\n=== Airline Company Report ===");
                Console.WriteLine($"Manager: {UserName}");
                Console.WriteLine($"Total Passengers: {Passenger.TotalPassengers}");
                Console.WriteLine($"Report Date: {DateTime.Now:  yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine(" All systems operational");
            }

            public void AddPilot(Airline airline)
            {
                Console.WriteLine("\n--- Adding New Pilot ---");

                int pilotId = ReadIntInput("Enter the pilot's ID: ");
                string pilotName = ReadStringInput("Enter the pilot's name: ");
                int pilotAge = ReadIntInput("Enter the pilot's age: ", Validator.IsValidAge);
                string licenseId = ReadStringInput("Enter the pilot's license ID: ");

                if (pilotId == -1 || pilotAge == -1 || string.IsNullOrWhiteSpace(licenseId))
                {
                    Console.WriteLine("Operation cancelled due to invalid input.");
                    return;
                }

                try
                {
                    var pilot = new Pilot(pilotName, pilotId, pilotAge, licenseId);
                    airline.AddPerson(pilot);
                    Console.WriteLine($" Pilot '{pilotName}' with license '{licenseId}' has been added successfully.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error adding pilot: {ex.Message}");
                }
            }

            private string ReadStringInput(string prompt)
            {
                Console.Write(prompt);
                return Console.ReadLine();
            }

            private int ReadIntInput(string prompt, Func<int, bool> validator = null)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    if (validator == null || validator(result))
                    {
                        return result;
                    }
                    else
                    {
                        Console.WriteLine("Input failed validation.");
                        return -1;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input: Please enter a number.");
                    return -1;
                }
            }

            public override void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine("Role: Manager");
            }
        }
    }
}