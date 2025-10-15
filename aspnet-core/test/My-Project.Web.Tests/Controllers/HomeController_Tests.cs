using System.Threading.Tasks;
using My-Project.Models.TokenAuth;
using My-Project.Web.Controllers;
using Shouldly;
using Xunit;

namespace My-Project.Web.Tests.Controllers
{
    public class HomeController_Tests: My-ProjectWebTestBase
    {
        [Fact]
        public async Task Index_Test()
        {
            await AuthenticateAsync(null, new AuthenticateModel
            {
                UserNameOrEmailAddress = "admin",
                Password = "123qwe"
            });

            //Act
            var response = await GetResponseAsStringAsync(
                GetUrl<HomeController>(nameof(HomeController.Index))
            );

            //Assert
            response.ShouldNotBeNullOrEmpty();
        }
    }
}