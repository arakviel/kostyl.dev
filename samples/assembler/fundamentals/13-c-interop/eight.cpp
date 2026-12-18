#include <iostream>

extern "C" long long calc(long long a1, long long a2, long long a3, long long a4,
                          long long a5, long long a6, long long a7, long long a8);

// еталон мовою C++
static long long expected(const long long (&a)[8]) {
    return a[0] - a[1] + a[2] - a[3] + a[4] - a[5] + a[6] - a[7];
}

int main() {
    long long a[8];
    for (long long& x : a)
        if (!(std::cin >> x)) return 1;
    std::cout << calc(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7])
              << " (C++: " << expected(a) << ")\n";
    return 0;
}
