#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <vector>

extern "C" long long sum_memory(const long long* items, long long count);
extern "C" long long sum_register(const long long* items, long long count);

// найкращий із 7 запусків, у наносекундах
template <class F>
double best_ns(F action) {
    double best = 1e300;
    for (int run = 0; run < 7; ++run) {
        auto start = std::chrono::steady_clock::now();
        action();
        std::chrono::duration<double, std::nano> time = std::chrono::steady_clock::now() - start;
        best = std::min(best, time.count());
    }
    return best;
}

int main() {
    long long count;
    if (!(std::cin >> count) || count < 1) return 1;
    std::vector<long long> items(count, 1);
    const long long repeat = 20000;
    long long a = 0, b = 0;
    double memory = best_ns([&] { for (long long r = 0; r < repeat; ++r) a = sum_memory(items.data(), count); });
    double reg = best_ns([&] { for (long long r = 0; r < repeat; ++r) b = sum_register(items.data(), count); });

    std::cout << std::fixed << std::setprecision(2);
    std::cout << "in memory:    " << memory / (repeat * count) << " ns per element, sum " << a << '\n';
    std::cout << "in registers: " << reg / (repeat * count) << " ns per element, sum " << b << '\n';
    return 0;
}
