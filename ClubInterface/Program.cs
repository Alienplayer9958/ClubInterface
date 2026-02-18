using System;
namespace ClubInterface
{
    interface IClub
    {
        //Properties
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Methods
        public string Fullname();
    }
    class Program
    {
        class ClubMember : IClub
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public string ClubName { get; set; }
            public int Age { get; set; }
            public bool IsActive { get; set; }

            public ClubMember()
            {
                Id = 0;
                FirstName = "";
                LastName = "";
                ClubName = "";
                Age = 0;
                IsActive = false;
            }

            public ClubMember(int id, string first, string last, string club, int age, bool active)
            {
                Id = id;
                FirstName = first;
                LastName = last;
                ClubName = club;
                Age = age;
                IsActive = active;
            }

            public string Fullname()
            {
                return FirstName + " " + LastName;
            }
            public void DisplayInfo()
            {
                Console.WriteLine($"ID: {Id}");
                Console.WriteLine($"Name: {Fullname()}");
                Console.WriteLine($"Club: {ClubName}");
                Console.WriteLine($"Age: {Age}");
                Console.WriteLine($"Active Member: {IsActive}");
            }
        }
    static void Main(string[] args)
        {
            ClubMember member = new ClubMember(1, "Alainna", "Carmon", "Color Guard", 18, true);
            member.DisplayInfo();
        }
    }
}