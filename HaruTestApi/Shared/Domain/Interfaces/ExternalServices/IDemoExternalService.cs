namespace HaruTestApi.Shared.Domain.Interfaces.ExternalServices
{
    public interface IDemoExternalService
    {
        Task<IEnumerable<object>> GetAllPosts();
        Task<object> GetPostById(int postId);
    }
}
