// Програма для профілювальника gprof: дві функції з різною вартістю.
#include <iostream>
#include <vector>

__attribute__((noinline)) long long by_rows(const std::vector<int>& m, int n) {
    long long sum = 0;
    for (int r = 0; r < n; ++r)
        for (int c = 0; c < n; ++c) sum += m[r * n + c];
    return sum;
}

__attribute__((noinline)) long long by_columns(const std::vector<int>& m, int n) {
    long long sum = 0;
    for (int c = 0; c < n; ++c)
        for (int r = 0; r < n; ++r) sum += m[r * n + c];
    return sum;
}

int main() {
    const int n = 4096;
    std::vector<int> m(n * n, 1);
    long long sum = 0;
    for (int i = 0; i < 20; ++i) {
        m[i] = i;                                   // щоб компілятор не виніс виклики з циклу
        sum += by_rows(m, n) + by_columns(m, n);
    }
    std::cout << sum << '\n';
    return 0;
}
