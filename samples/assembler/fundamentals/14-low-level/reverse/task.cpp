// Функція для практичного завдання: що вона обчислює?
extern "C" int unknown(int a, int b) {
    int r = 0;
    while (b > 0) {
        if (b & 1)
            r += a;
        a <<= 1;
        b >>= 1;
    }
    return r;
}
