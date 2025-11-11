using AppContext = HaruTestApi.Core.Context.AppContext;

namespace HaruTestApi.TestEntity.Application
{
    public class TestEntityUseCases(AppContext context)
    {
        public async Task<string> TestService()
        {
            return await context.Services.Demo.GetDemoMessage();
        }

        public async Task<object> TestExternalService()
        {
            return await context.ExternalServices.Demo.GetAllPosts();
        }
    }
}
