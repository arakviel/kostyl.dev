#include <algorithm>
#include <chrono>
#include <iomanip>
#include <iostream>
#include <random>
#include <vector>

extern "C" long long sum_branch(const int* items, long long count);
extern "C" long long sum_cmov(const int* items, long long count);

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
    long long n;
    if (!(std::cin >> n) || n < 1) return 1;
    std::mt19937 random(1);
    std::vector<int> items(n);
    for (int& x : items) x = static_cast<int>(random() % 256);

    std::cout << std::fixed << std::setprecision(2);
    for (const char* order : {"random", "sorted"}) {
        long long a = 0, b = 0;
        double branch_ns = best_ns([&] { a = sum_branch(items.data(), n); });
        double cmov_ns = best_ns([&] { b = sum_cmov(items.data(), n); });
        std::cout << order << " branch: " << branch_ns / n << " ns, sum " << a << '\n';
        std::cout << order << " cmov:   " << cmov_ns / n << " ns, sum " << b << '\n';
        std::sort(items.begin(), items.end());            // другий прохід - ті самі числа по порядку
    }
    return 0;
}
