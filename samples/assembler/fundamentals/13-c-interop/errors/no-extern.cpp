#include <iostream>

// помилка: без extern "C" компілятор шукає змінене ім'я
long long calc(long long a, long long b, long long c);

int main() {
    std::cout << calc(5, 7, 2) << '\n';
    return 0;
}
