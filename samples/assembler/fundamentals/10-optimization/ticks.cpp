#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>

extern "C" unsigned long long ticks();
extern "C" void spin(long long n);

int main() {
    long long n;
    if (!(std::cin >> n) || n < 1) return 1;

    // частота лічильника: скільки тактів минає за 200 мс
    auto start = std::chrono::steady_clock::now();
    unsigned long long first = ticks();
    while (std::chrono::steady_clock::now() - start < std::chrono::milliseconds(200)) {}
    unsigned long long last = ticks();
    std::chrono::duration<double, std::nano> passed = std::chrono::steady_clock::now() - start;

    unsigned long long empty = ~0ULL, work = ~0ULL;
    for (int run = 0; run < 1000; ++run) {
        unsigned long long a = ticks();
        unsigned long long b = ticks();
        empty = std::min(empty, b - a);
        a = ticks();
        spin(n);
        b = ticks();
        work = std::min(work, b - a);
    }

    std::cout << std::fixed << std::setprecision(2);
    std::cout << "TSC: " << (last - first) / passed.count() << " GHz\n";
    std::cout << "empty interval: " << empty << " ticks\n";
    std::cout << "spin(" << n << "): " << work << " ticks, "
              << static_cast<double>(work - empty) / n << " per iteration\n";
    return 0;
}
