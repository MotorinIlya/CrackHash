using System.ComponentModel.DataAnnotations;

namespace Worker.Model.Entities;

public class ManagerUrl
{
    [Required]
    public string Url { get; set; }
}