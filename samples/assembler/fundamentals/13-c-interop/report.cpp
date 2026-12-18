#include <iostream>
#include <vector>

extern "C" long long calc(const long long* data, long long n);

int main() {
    std::vector<long long> data;
    for (long long x; std::cin >> x;) data.push_back(x);
    long long sum = calc(data.data(), static_cast<long long>(data.size()));
    std::cout << "sum = " << sum << '\n';
    return 0;
}
