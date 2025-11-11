using System.Net;

namespace HaruTestApi.Core.Exceptions
{
    public abstract class BaseException : Exception
    {
        protected BaseException(string message) : base(message) { }
        public abstract HttpStatusCode StatusCode { get; }
    }
}
