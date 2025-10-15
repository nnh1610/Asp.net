using System.ComponentModel.DataAnnotations;

namespace My-Project.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}