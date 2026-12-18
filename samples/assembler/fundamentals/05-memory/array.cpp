#include <iostream>

extern "C" long long calc(int* data, long long i, long long value);

int main() {
    long long i, value;
    if (!(std::cin >> i >> value)) return 1;
    int data[5] = {10, 20, 30, 40, 50};
    long long result = calc(data, i, value);
    std::cout << result << " |";
    for (int x : data) std::cout << ' ' << x;
    std::cout << '\n';
    return 0;
}
