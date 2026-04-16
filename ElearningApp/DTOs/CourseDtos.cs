using System.ComponentModel.DataAnnotations;
public class CourseCreateDto
{
   [Required]
    public string Title { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";
    public string TutorName { get; set; } = "";
    public int CreatedBy { get; set; }
}

public class CourseReadDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string TutorName { get; set; } = "";
}