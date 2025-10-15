using System.Threading.Tasks;
using My-Project.Configuration.Dto;

namespace My-Project.Configuration
{
    public interface IConfigurationAppService
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
