// 256-бітні числа з чотирьох слів. Вхід і вивід шістнадцяткові, старше слово першим.
#include <cstdint>
#include <cstdio>
#include <iostream>

extern "C" uint64_t calc(const uint64_t* a, const uint64_t* b, uint64_t* r, uint64_t n);

static void print(const char* name, const uint64_t* x) {
    std::printf("%s =", name);
    for (int i = 3; i >= 0; i--) std::printf(" %016llX", static_cast<unsigned long long>(x[i]));
    std::printf("\n");
}

int main() {
    uint64_t a[4], b[4], r[4];
    std::cin >> std::hex;
    for (int i = 3; i >= 0; i--) std::cin >> a[i];
    for (int i = 3; i >= 0; i--) std::cin >> b[i];
    if (!std::cin) return 1;
    uint64_t carry = calc(a, b, r, 4);
    print("a    ", a);
    print("b    ", b);
    print("a + b", r);
    std::printf("carry = %llu\n", static_cast<unsigned long long>(carry));
    return 0;
}
