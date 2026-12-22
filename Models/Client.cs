using System.ComponentModel.DataAnnotations;

namespace ClientManagement.API.Models;

public class Client
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = "";

    [Required, MaxLength(150)]
    public string Email { get; set; } = "";

    [MaxLength(20)]
    public string Phone { get; set; } = "";

    public DateTime RegistrationDate { get; set; }

    public string? ContractFileName { get; set; }

    public string? ContractOriginalName { get; set; }
}
