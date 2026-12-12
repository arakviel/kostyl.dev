// Чого extension-блок не дозволяє
static class TextExtensions
{
    extension(string text)
    {
        private int _calls;
    }

    extension(string)
    {
        public int Size => 0;
    }
}
