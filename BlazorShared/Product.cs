using System.ComponentModel.DataAnnotations;

namespace BlazorShared;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название товара.")]
    [StringLength(100, ErrorMessage = "Название не должно быть длиннее 100 символов.")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 9999999, ErrorMessage = "Цена должна быть больше 0.")]
    public decimal Price { get; set; }

    [Range(0, 1000000, ErrorMessage = "Количество не может быть отрицательным.")]
    public int Quantity { get; set; }

    [StringLength(500, ErrorMessage = "Описание не должно быть длиннее 500 символов.")]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
