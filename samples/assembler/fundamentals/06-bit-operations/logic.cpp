// Побітові операції над двома байтами: вивід у двійковій системі.
#include <bitset>
#include <cstdint>
#include <iostream>

extern "C" void calc(uint64_t a, uint64_t b, uint64_t* r);

int main() {
    uint64_t a, b, r[4];
    if (!(std::cin >> a >> b)) return 1;
    calc(a, b, r);
    std::cout << "a       " << std::bitset<8>(a) << '\n'
              << "b       " << std::bitset<8>(b) << '\n'
              << "a and b " << std::bitset<8>(r[0]) << '\n'
              << "a or b  " << std::bitset<8>(r[1]) << '\n'
              << "a xor b " << std::bitset<8>(r[2]) << '\n'
              << "not a   " << std::bitset<8>(r[3]) << '\n';
    return 0;
}
