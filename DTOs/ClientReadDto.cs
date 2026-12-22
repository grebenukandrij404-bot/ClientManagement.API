namespace ClientManagement.API.DTOs;

public class ClientReadDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime RegistrationDate { get; set; }
}
