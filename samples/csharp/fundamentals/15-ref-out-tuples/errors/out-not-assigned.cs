static bool TryHalve(int x, out int half)
{
    if (x % 2 != 0)
        return false;
    half = x / 2;
    return true;
}
