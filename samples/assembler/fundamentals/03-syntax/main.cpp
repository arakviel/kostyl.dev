#include <iostream>

extern "C" {
    long long bonus = 1000;     // змінна C++, яку читає асемблерний код
    long long calc(long long a, long long b, long long c);
}

int main() {
    long long a, b, c;
    if (!(std::cin >> a >> b >> c)) return 1;
    std::cout << calc(a, b, c) << '\n';
    return 0;
}
