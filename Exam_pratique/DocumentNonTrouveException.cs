
namespace Exam_pratique
{
    [Serializable]
    internal class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException()
        {
        }

        public DocumentNonTrouveException(string? message) : base(message)
        {
        }

        public DocumentNonTrouveException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}