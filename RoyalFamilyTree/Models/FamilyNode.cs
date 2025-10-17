using System.Collections.Generic;
using System.Linq;

namespace RoyalFamilyTree.Models
{
    public class FamilyNode
    {
        public RoyalMember Member { get; set; }
        public List<FamilyNode> Children { get; set; } = new();

        public FamilyNode(RoyalMember member)
        {
            Member = member;
        }

        public void AddChild(FamilyNode child)
        {
            Children.Add(child);
        }

        
        public FamilyNode? FindById(System.Guid id)
        {
            if (Member.Id == id) return this;
            foreach (var c in Children)
            {
                var found = c.FindById(id);
                if (found != null) return found;
            }
            return null;
        }

        
        public FamilyNode? FindByName(string name)
        {
            if (Member.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase)) return this;
            foreach (var c in Children)
            {
                var found = c.FindByName(name);
                if (found != null) return found;
            }
            return null;
        }
    }
}
