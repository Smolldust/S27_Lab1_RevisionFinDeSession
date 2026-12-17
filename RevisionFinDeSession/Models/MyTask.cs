using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RevisionFinDeSession.Models
{
    
    public class MyTask
    {
        public int Id { get; set; }

        [DisplayName("Name")]
        [Required(ErrorMessage = "NameRequired")]
        [StringLength(64, MinimumLength = 4, ErrorMessage = "NameLength")]
        public string Name { get; set; } = null!;

        [DisplayName("Comments")]
        [Required(ErrorMessage = "CommentsRequired")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "CommentsLength")]
        public string Comments { get; set; } = null!;

        public DateTime? CompletionDate { get; set; }

        // Relation
        public int ProjectId { get; set; }                 // clé étrangère
        [JsonIgnore]                                       // évite la boucle JSON (cours 21)
        [ValidateNever]
        public virtual Project Project { get; set; } = null!;
    }

}
