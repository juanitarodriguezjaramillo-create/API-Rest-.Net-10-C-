using System.ComponentModel.DataAnnotations;
namespace JobsApi.Models;

/// <summary>
/// un empleo. se usa tanto para Leer de la base de datos como para el JSON del frontend.
/// [Required] hace que la API responsa 400 actomaticamente si falta el dato.
/// </summary>

public class Job
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Title { get; set; } = "";
    [Required]
    public string Type { get; set; } = ""; // Full-time, Part-time, Remote, Internship
    [Required]
    public string Description { get; set; } = "";
    [Required]
    public string Location { get; set; } = "";
    [Required]
    public string Salary { get; set; } = "";
    [Required]
    public Company Company { get; set; } = new();
}