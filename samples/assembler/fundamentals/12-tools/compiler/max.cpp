// те саме, що calc з calc.asm, але написане на C++
extern "C" long long calc(const long long* items, long long count)
{
    if (count <= 0)
        return 0;

    long long best = items[0];
    for (long long i = 1; i < count; ++i)
        if (items[i] > best)
            best = items[i];
    return best;
}
