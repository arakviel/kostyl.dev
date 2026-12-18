// 128-бітні числа: [0] - молодші 64 біти, [1] - старші. Вхід і вивід шістнадцяткові.
#include <cstdint>
#include <cstdio>
#include <iostream>

extern "C" void calc(const uint64_t* a, const uint64_t* b, uint64_t* r);
extern "C" void diff(const uint64_t* a, const uint64_t* b, uint64_t* r);
extern "C" void twice(uint64_t* a);

static void print(const char* name, const uint64_t* x) {
    std::printf("%s = %016llX %016llX\n", name,
                static_cast<unsigned long long>(x[1]), static_cast<unsigned long long>(x[0]));
}

int main() {
    uint64_t a[2], b[2], r[2];
    if (!(std::cin >> std::hex >> a[1] >> a[0] >> b[1] >> b[0])) return 1;
    print("a    ", a);
    print("b    ", b);
    calc(a, b, r);
    print("a + b", r);
    diff(a, b, r);
    print("a - b", r);
    twice(a);
    print("a * 2", a);
    return 0;
}
