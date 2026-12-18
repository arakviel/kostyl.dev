#include <cstdint>
#include <iostream>

extern "C" long long calc(long long x);

// buf має лежати за адресою, кратною 16. Компілятор розраховує, що під час call
// стек уже вирівняний, тому залишок показує, чи це так.
extern "C" long long probe(long long x) {
    alignas(16) volatile char buf[16];
    buf[0] = 0;
    volatile std::uintptr_t address = reinterpret_cast<std::uintptr_t>(&buf[0]);
    return static_cast<long long>(address % 16) * 1000 + x;
}

int main() {
    long long x;
    if (!(std::cin >> x)) return 1;
    std::cout << calc(x) << '\n';
    return 0;
}
