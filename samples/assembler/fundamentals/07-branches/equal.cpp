#include <algorithm>
#include <iostream>
#include <string>

extern "C" long long calc(const char* first, const char* second, long long count);

int main() {
    std::string first, second;
    if (!(std::cin >> first >> second)) return 1;
    // +1: порівнюється і нульовий байт, тому "cat" і "cats" різні
    long long count = std::min(first.size(), second.size()) + 1;
    std::cout << calc(first.c_str(), second.c_str(), count) << '\n';
    return 0;
}
