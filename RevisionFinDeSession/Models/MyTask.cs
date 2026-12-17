using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RevisionFinDeSession.Models
{
    
    public class MyTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(64, MinimumLength = 4)]
        public string Name { get; set; } = null!;

        [Required]
        [StringLength(1024, MinimumLength = 10)]
        public string Comments { get; set; } = null!;

        public DateTime? CompletionDate { get; set; }

        // Relation
        public int ProjectId { get; set; }                 // clé étrangère
        [JsonIgnore]                                       // évite la boucle JSON (cours 21)
        public virtual Project Project { get; set; } = null!;
    }

}
