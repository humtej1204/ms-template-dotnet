namespace HaruTestApi.Core.Context
{
    public class AppContext
    {
        public AppRepositories Repositories { get; }
        public AppServices Services { get; }
        public AppExternalServices ExternalServices { get; }

        public AppContext(
            AppRepositories repositories,
            AppServices services,
            AppExternalServices externalServices
        )
        {
            Repositories = repositories;
            Services = services;
            ExternalServices = externalServices;
        }
    }
}
