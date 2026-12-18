#include <iostream>
#include <vector>

extern "C" void calc(long long* data, long long n);

int main() {
    std::vector<long long> data;
    for (long long x; std::cin >> x;) data.push_back(x);
    calc(data.data(), static_cast<long long>(data.size()));
    for (long long x : data) std::cout << x << ' ';
    std::cout << '\n';
    return 0;
}
