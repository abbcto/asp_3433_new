using System.ComponentModel.DataAnnotations;

namespace WebApplication3.Models;

public class Comment
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Укажите имя")]
    [StringLength(50, MinimumLength = 2)]
    public string Author { get; set; } = "";
    
    [Required(ErrorMessage = "Введите комментарий")]
    [MinLength(10, ErrorMessage = "Минимум 10 символов")]
    public string Text { get; set; } = "";
    
    public DateTime CreatedAt { get; set; }

    // Связь со статьей (Foreign Key)
    public int ArticleId { get; set; }
    public Article? Article { get; set; } 
}