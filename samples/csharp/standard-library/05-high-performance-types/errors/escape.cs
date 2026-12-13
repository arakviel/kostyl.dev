// Span на стекову пам'ять не можна повернути з методу
Span<int> result = Create();

static Span<int> Create()
{
    Span<int> local = stackalloc int[4];
    return local;
}
