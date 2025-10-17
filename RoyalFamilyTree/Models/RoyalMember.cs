using System;

namespace RoyalFamilyTree.Models
{
    public class RoyalMember
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public bool IsAlive { get; set; } = true;

        public RoyalMember() { }

        public RoyalMember(string name, DateTime dob, bool isAlive = true)
        {
            Name = name;
            DateOfBirth = dob;
            IsAlive = isAlive;
        }

        public override string ToString()
        {
            return $"{Name} ({DateOfBirth:yyyy-MM-dd}) {(IsAlive ? "" : "[deceased]")}";
        }
    }
}
