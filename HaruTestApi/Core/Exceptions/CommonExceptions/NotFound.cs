using System.Net;

namespace HaruTestApi.Core.Exceptions.CommonExceptions
{
    public class NotFound : BaseException
    {
        public NotFound(string message) : base(message) {}

        public override HttpStatusCode StatusCode => HttpStatusCode.NotFound;
    }
}
