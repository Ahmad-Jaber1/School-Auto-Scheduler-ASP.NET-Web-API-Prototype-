namespace Entities.Exceptions
{
    public class NotFoundSectionException : Exception, INotFoundException
    {
        public NotFoundSectionException(string message) : base(message) { }
    }
}
