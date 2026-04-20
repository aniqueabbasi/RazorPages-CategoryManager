using System.ComponentModel.DataAnnotations;

public class Category

{
    // this is known as  data anotation and by doing this it will make id as a primary key
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Range(18, 100)]
    public int Age { get; set; }

    [Required]                 // must not be empty
    [EmailAddress]             // must be valid email
    public string? Email { get; set; }

    public int DisplayOrder { get; set; }
}