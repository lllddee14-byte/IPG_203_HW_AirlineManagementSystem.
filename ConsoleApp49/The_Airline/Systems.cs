using System;
using System.Collections.Generic;
using System.Linq;
using static AirlineManagementSystem.The_Airline.Program;

namespace AirlineManagementSystem
{
    namespace The_Airline
    {
        // صف لإدارة الأشخاص
        internal class Airline
        {
            private List<Person> people = new List<Person>();

            public void AddPerson(Person person)
            {
                if (people.Any(p => p.ID == person.ID))
                {
                    Console.WriteLine($"Error: A person with ID {person.ID} already exists. Not added.");
                    return;
                }
                people.Add(person);
            }

            public void DisplayAllPeople()
            {
                Console.WriteLine("\n--- Airline Personnel & Passengers ---");
                if (people.Count == 0)
                {
                    Console.WriteLine("No individuals registered yet.");
                    return;
                }

                foreach (var person in people)
                {
                    person.DisplayInfo();
                    Console.WriteLine("---------  ---------   -------------    -------");
                }
            }
        }

        // صف لإدارة الرحلات والأحداث
        public class Flight
        {
            public delegate void FlightStatusHandler(string flightNumber, string status);
            public event FlightStatusHandler FlightStatusChanged;

            public string FlightNumber { get; }
            public string Destination { get; }
            private string _status;

            public Flight(string flightNumber, string destination)
            {
                FlightNumber = flightNumber;
                Destination = destination;
                _status = "Scheduled";
            }

            public void UpdateStatus(string newStatus)
            {
                if (string.IsNullOrWhiteSpace(newStatus))
                {
                    Console.WriteLine("Error: Flight status cannot be empty.");
                    return;
                }

                _status = newStatus;
                Console.WriteLine($"\nFlight {FlightNumber} status updated to: '{_status}'");
                OnFlightStatusChanged();
            }

            protected virtual void OnFlightStatusChanged()
            {
                FlightStatusChanged?.Invoke(FlightNumber, _status);
            }
        }

        // صف ساكن للمساعدة في التحقق
        public static class Validator
        {
            public static bool IsValidAge(int age)
            {
                return age > 0 && age < 120;
            }

            public static bool IsValidId(int id)
            {
                return id > 0;
            }
        }
    }
}
