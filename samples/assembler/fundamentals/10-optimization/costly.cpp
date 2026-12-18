#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <random>
#include <vector>

extern "C" unsigned long long tenth_div(const unsigned long long* items, long long count);
extern "C" unsigned long long tenth_mul(const unsigned long long* items, long long count);
extern "C" void spin_loop(long long n);
extern "C" void spin_dec(long long n);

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
    long long count, spins;
    if (!(std::cin >> count >> spins) || count < 1 || spins < 1) return 1;
    std::mt19937_64 random(1);
    std::vector<unsigned long long> items(count);
    for (auto& x : items) x = random();                 // великі 64-бітні числа
    const long long repeat = 5000;
    unsigned long long a = 0, b = 0;
    double div_ns = best_ns([&] { for (long long r = 0; r < repeat; ++r) a = tenth_div(items.data(), count); });
    double mul_ns = best_ns([&] { for (long long r = 0; r < repeat; ++r) b = tenth_mul(items.data(), count); });
    double loop_ns = best_ns([&] { spin_loop(spins); });
    double dec_ns = best_ns([&] { spin_dec(spins); });

    std::cout << std::fixed << std::setprecision(2);
    std::cout << "div:     " << div_ns / (repeat * count) << " ns per element\n";
    std::cout << "mul:     " << mul_ns / (repeat * count) << " ns per element\n";
    std::cout << "same sums: " << (a == b ? "yes" : "NO") << '\n';
    std::cout << "loop:    " << loop_ns / spins << " ns per iteration\n";
    std::cout << "dec jnz: " << dec_ns / spins << " ns per iteration\n";
    return 0;
}
