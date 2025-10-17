using RoyalFamilyTree.Models;
using System;
using System.Collections.Generic;

namespace RoyalFamilyTree.Services
{
    public class FamilyTreeService
    {
        public FamilyNode Root { get; private set; }

        public FamilyTreeService()
        {
            Root = SeedInitialTree();
        }

        private FamilyNode SeedInitialTree()
        {
        
            var charles = new RoyalMember("Charles III", new DateTime(1948, 11, 14), true);
            var root = new FamilyNode(charles);

    
            var william = new FamilyNode(new RoyalMember("Prince William", new DateTime(1982, 6, 21)));
            var harry = new FamilyNode(new RoyalMember("Prince Harry", new DateTime(1984, 9, 15)));


            william.AddChild(new FamilyNode(new RoyalMember("Prince George", new DateTime(2013, 7, 22))));
            william.AddChild(new FamilyNode(new RoyalMember("Princess Charlotte", new DateTime(2015, 5, 2))));
            william.AddChild(new FamilyNode(new RoyalMember("Prince Louis", new DateTime(2018, 4, 23))));

       
            harry.AddChild(new FamilyNode(new RoyalMember("Archie Mountbatten-Windsor", new DateTime(2019, 5, 6))));
            harry.AddChild(new FamilyNode(new RoyalMember("Lilibet Mountbatten-Windsor", new DateTime(2021, 6, 4))));

            root.AddChild(william);
            root.AddChild(harry);

            return root;
        }

        public FamilyNode? AddChild(Guid parentId, RoyalMember child)
        {
            var parentNode = Root.FindById(parentId);
            if (parentNode == null) return null;
            var childNode = new FamilyNode(child);
            parentNode.AddChild(childNode);
            return childNode;
        }


        public List<FamilyNode> DFS_PreOrder(bool includeDeceased = false)
        {
            var result = new List<FamilyNode>();
            void Recurse(FamilyNode node)
            {
                if (includeDeceased || node.Member.IsAlive)
                    result.Add(node);
                foreach (var c in node.Children)
                    Recurse(c);
            }
            Recurse(Root);
            return result;
        }


        public List<FamilyNode> BFS(bool includeDeceased = false)
        {
            var result = new List<FamilyNode>();
            var q = new Queue<FamilyNode>();
            q.Enqueue(Root);
            while (q.Count > 0)
            {
                var node = q.Dequeue();
                if (includeDeceased || node.Member.IsAlive)
                    result.Add(node);
                foreach (var c in node.Children)
                    q.Enqueue(c);
            }
            return result;
        }


        public FamilyNode? FindByName(string name)
        {
            return Root.FindByName(name);
        }

        public int? GetSuccessionPosition(string name)
        {
            var list = DFS_PreOrder(includeDeceased: false);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Member.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return i + 1;
            }
            return null;
        }
    }
}
