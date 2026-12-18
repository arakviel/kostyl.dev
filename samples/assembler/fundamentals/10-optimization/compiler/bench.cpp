#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <vector>

extern "C" int cpp_sum(const int* items, long long count);      // sum.cpp
extern "C" int hand_sum(const int* items, long long count);     // compare.asm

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
    std::cout << std::fixed << std::setprecision(3);
    for (long long count : {4096LL, 16LL * 1024 * 1024}) {
        std::vector<int> items(count, 1);
        long long repeat = std::max(1LL, 64'000'000 / count);
        int a = 0, b = 0;
        double compiler = best_ns([&] { for (long long r = 0; r < repeat; ++r) a = cpp_sum(items.data(), count); });
        double hand = best_ns([&] { for (long long r = 0; r < repeat; ++r) b = hand_sum(items.data(), count); });
        std::cout << "  " << count * 4 / 1024 << " KB: C++ " << compiler / (repeat * count)
                  << " ns, hand asm " << hand / (repeat * count) << " ns per element"
                  << (a == b ? "" : " DIFFERENT SUMS") << '\n';
    }
    return 0;
}
