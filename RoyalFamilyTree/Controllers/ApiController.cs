using Microsoft.AspNetCore.Mvc;
using RoyalFamilyTree.Models;
using RoyalFamilyTree.Services;
using System;
using System.Linq;

namespace RoyalFamilyTree.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly FamilyTreeService _tree;

        public ApiController(FamilyTreeService tree)
        {
            _tree = tree;
        }

  
        [HttpGet("tree")]
        public IActionResult GetTree()
        {
            return Ok(SerializeNode(_tree.Root));
        }

        private object SerializeNode(FamilyNode node)
        {
            return new
            {
                id = node.Member.Id,
                name = node.Member.Name,
                dob = node.Member.DateOfBirth.ToString("yyyy-MM-dd"),
                isAlive = node.Member.IsAlive,
                children = node.Children.Select(SerializeNode)
            };
        }

        [HttpPost("addChild")]
        public IActionResult AddChild([FromBody] AddChildDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var child = new RoyalMember(dto.Name, dto.DateOfBirth, dto.IsAlive);
            var added = _tree.AddChild(dto.ParentId, child);
            if (added == null) return NotFound("Parent not found");
            return Ok(new { success = true, id = added.Member.Id });
        }

        public class AddChildDto
        {
            public Guid ParentId { get; set; }
            public string Name { get; set; } = "";
            public DateTime DateOfBirth { get; set; }
            public bool IsAlive { get; set; } = true;
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return BadRequest("name required");
            var node = _tree.FindByName(name);
            if (node == null) return NotFound();
            var pos = _tree.GetSuccessionPosition(node.Member.Name);
            return Ok(new
            {
                id = node.Member.Id,
                name = node.Member.Name,
                dob = node.Member.DateOfBirth.ToString("yyyy-MM-dd"),
                isAlive = node.Member.IsAlive,
                successionPosition = pos
            });
        }

        [HttpGet("dfs")]
        public IActionResult Dfs([FromQuery] bool includeDeceased = false)
        {
            var list = _tree.DFS_PreOrder(includeDeceased);
            return Ok(list.Select(n => new { name = n.Member.Name, dob = n.Member.DateOfBirth.ToString("yyyy-MM-dd"), isAlive = n.Member.IsAlive }));
        }

        [HttpGet("bfs")]
        public IActionResult Bfs([FromQuery] bool includeDeceased = false)
        {
            var list = _tree.BFS(includeDeceased);
            return Ok(list.Select(n => new { name = n.Member.Name, dob = n.Member.DateOfBirth.ToString("yyyy-MM-dd"), isAlive = n.Member.IsAlive }));
        }
    }
}
