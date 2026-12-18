#include <iostream>

extern "C" long long calc(const char* text, long long i);

int main() {
    long long i;
    if (!(std::cin >> i)) return 1;
    // "\xD0\x96\xD0\xB8" — це «Жи» в кодуванні UTF-8
    std::cout << calc("Hello", i) << ' ' << calc("\xD0\x96\xD0\xB8", i) << '\n';
    return 0;
}
