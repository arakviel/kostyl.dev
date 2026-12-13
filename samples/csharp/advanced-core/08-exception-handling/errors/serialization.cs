// Конструктор для серіалізації застарів
using System.Runtime.Serialization;

throw new OldException();

class OldException : Exception
{
    public OldException() { }

    protected OldException(SerializationInfo info, StreamingContext context) : base(info, context) { }
}
