using System.ComponentModel.DataAnnotations;

namespace Model.Entities;

public class ManagerUrl
{
    [Required]
    public string Url { get; set; }
}