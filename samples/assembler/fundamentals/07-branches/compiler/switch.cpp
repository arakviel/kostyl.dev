extern "C" long long calc(long long op, long long x, long long y) {
    switch (op) {
        case 0: return x + y;
        case 1: return x - y;
        case 2: return x * y;
        case 3: return x / y;
        case 4: return x % y;
        case 5: return x & y;
        case 6: return x | y;
        case 7: return x ^ y;
        default: return -1;
    }
}
