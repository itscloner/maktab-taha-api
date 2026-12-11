using MaktabTaha.Domain.Common;
using System.Text.Json.Serialization;

namespace MaktabTaha.Domain.Entites
{
    public class Permission : BaseEntity<int>
    {
        public string Title { get; set; }
        public string Key { get; set; }
        public string? Path { get; set; }
        public string? Icon { get; set; }
        public int? ParentId { get; set; }
        public int SortOrder { get; set; }

        [JsonIgnore]
        public Permission? Parent { get; set; }

        public ICollection<Permission> Children { get; set; } = new List<Permission>();

        [JsonIgnore]
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}