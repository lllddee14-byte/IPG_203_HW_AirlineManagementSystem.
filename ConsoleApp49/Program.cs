using System;
using System.Linq; 

namespace AirlineManagementSystem
{
    namespace The_Airline
    {
        // * الواجهة الرئيسية لنظام إدارة بيانات رحلات الطيران *
        internal class Program
        {
            // الدالة المعالجة للحدث (يجب أن تكون ساكنة لأنها تُستخدم في Main الساكنة)
            public static void FlightStatusListener(string flightNumber, string status)
            {
                Console.WriteLine($" NOTIFICATION: Flight {flightNumber} is now {status}. Please proceed accordingly.");
            }

            // نقطة انطلاق البرنامج الرئيسية
            public static void Main(string[] args)
            {
                Airline airline = new Airline();
                Flight flight = new Flight("SA286", "Riyadh");

                // الاشتراك في الحدث: ربط الدالة المعالجة بالحدث
                flight.FlightStatusChanged += FlightStatusListener;

                Console.WriteLine("                  ** Airlines Management System ** ");
                Console.WriteLine("                           * Welcome  * ");


                // استخدام دالة مساعدة لتأمين قراءة المدخلات
                int userId = ReadIntInput("Enter your ID: ", Validator.IsValidId);
                if (userId == -1) return;

                string userName = ReadStringInput("Enter your name: ");
                if (string.IsNullOrWhiteSpace(userName))
                {
                    Console.WriteLine("User name cannot be empty. Exiting application.");
                    return;
                }

                int age = ReadIntInput("Enter your age: ", Validator.IsValidAge);
                if (age == -1) return;

                Console.WriteLine("\nSelect your role:");
                Console.WriteLine("1- Manager");
                Console.WriteLine("2- Pilot");
                Console.WriteLine("3- Passenger");
                string roleChoice = Console.ReadLine()?.Trim();

                try
                {
                    if (roleChoice == "1")
                    {
                        var manager = new AirlineManager(userName, userId, age);
                        airline.AddPerson(manager);
                        Console.WriteLine(" Manager registered successfully.");
                        manager.PerformTask();
                        manager.DisplayCompanyReport();
                        manager.AddPilot(airline); // المدير يضيف طيار جديد
                    }
                    else if (roleChoice == "2")
                    {
                        string license = ReadStringInput("Enter your license ID: ");
                        if (string.IsNullOrWhiteSpace(license))
                        {
                            Console.WriteLine("License ID cannot be empty. Exiting application.");
                            return;
                        }
                        var pilot = new Pilot(userName, userId, age, license);
                        airline.AddPerson(pilot);
                        Console.WriteLine(" Pilot registered successfully.");
                        pilot.PerformTask();
                        pilot.PerformAircraftInspection();
                        pilot.AddPassenger(airline); // الطيار يضيف مسافر جديد
                    }
                    else if (roleChoice == "3")
                    {
                        var passenger = new Passenger(userName, userId, age);
                        airline.AddPerson(passenger);
                        Console.WriteLine(" Passenger registered successfully.");

                        passenger.PerformTask();
                        passenger.DisplayFlightSchedule();

                        // تحسين: جعل التصويت للوجبة اختياريًا مع رسالة واضحة
                        Console.Write("\nDo you want to vote for your meal? (y/n): ");
                        string voteChoice = Console.ReadLine()?.ToLower();
                        if (voteChoice == "y" || voteChoice == "yes")
                        {
                            passenger.VoteForMeal();
                        }
                        else
                        {
                            Console.WriteLine("Meal voting skipped.");
                        }

                        passenger.DisplayPassengerDetails();

                        // تحديث حالة الرحلة، مما يؤدي إلى إطلاق الحدث وإعلام المشتركين
                        flight.UpdateStatus("Boarding Now");
                    }
                    else
                    {
                        Console.WriteLine(" Invalid role selected. Exiting application.");
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Registration Error: {ex.Message} Exiting application.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }

                airline.DisplayAllPeople();
                // عرض القيمة من الخاصية الساكنة
                Console.WriteLine($"\n Total registered passengers today: {Passenger.TotalPassengers}");

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }

            // دوال مساعدة تستخدم في البرنامج
            private static string ReadStringInput(string prompt)
            {
                Console.Write(prompt);
                return Console.ReadLine();
            }

            private static int ReadIntInput(string prompt, Func<int, bool> validator = null)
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
                        Console.WriteLine("Input failed validation (e.g., age must be 1-119, ID must be positive). Exiting application.");
                        return -1;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input: Please enter a number. Exiting application.");
                    return -1;
                }
            }
        }
    }
}