using System.ComponentModel.DataAnnotations;

namespace ComputersManagementAPI.DTOs;

public class UpdatePCRequestDto
{
    [Required(ErrorMessage = "Nazwa komputera jest wymagana.")]
    [StringLength(50, ErrorMessage = "Nazwa nie może przekraczać 50 znaków.")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Waga komputera jest wymagana.")]
    [Range(0.1, 500.0, ErrorMessage = "Waga musi mieścić się w przedziale od 0.1 do 500 kg.")]
    public double Weight { get; set; }

    [Required(ErrorMessage = "Okres gwarancji jest wymagany.")]
    [Range(0, 120, ErrorMessage = "Gwarancja musi wynosić od 0 do 120 miesięcy.")]
    public int Warranty { get; set; }

    [Required(ErrorMessage = "Data utworzenia jest wymagana.")]
    public DateTime CreatedAt { get; set; }

    [Required(ErrorMessage = "Stan magazynowy jest wymagany.")]
    [Range(0, int.MaxValue, ErrorMessage = "Stan magazynowy nie może być ujemny.")]
    public int Stock { get; set; }
}