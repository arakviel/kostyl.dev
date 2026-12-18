// Прапорці після 8-бітних add і sub. Рядок входу: знак операції та два байти (0..255).
#include <cstdint>
#include <cstdio>
#include <iostream>

extern "C" uint64_t calc(uint64_t a, uint64_t b);   // RFLAGS після a + b
extern "C" uint64_t diff(uint64_t a, uint64_t b);   // RFLAGS після a - b

int main() {
    char op;
    unsigned a, b;
    if (!(std::cin >> op >> a >> b)) return 1;
    uint64_t f = op == '+' ? calc(a, b) : diff(a, b);
    uint8_t r = static_cast<uint8_t>(op == '+' ? a + b : a - b);
    std::printf("%3u %c %3u = %02X | %3u | %4d | CF=%d OF=%d SF=%d ZF=%d\n",
                a, op, b, r, r, static_cast<int8_t>(r),
                int(f & 1), int(f >> 11 & 1), int(f >> 7 & 1), int(f >> 6 & 1));
    return 0;
}
