using System.ComponentModel.DataAnnotations;

namespace Worker.Model.Entities;

public class WorkerUrl
{
    [Required]
    public string Url { get; set; }
}