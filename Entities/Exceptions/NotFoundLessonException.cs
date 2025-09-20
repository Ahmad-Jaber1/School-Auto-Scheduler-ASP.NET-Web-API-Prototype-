namespace Entities.Exceptions
{
    public class NotFoundLessonException : Exception, INotFoundException
    {
        public NotFoundLessonException(string message) : base(message) { }
    }
}
