#include <cstdlib>
#include <exception>
#include <iostream>
#include <stdexcept>

extern "C" long long thrower(long long x) {
    if (x < 0) throw std::runtime_error("negative value");
    return x * 2;
}

extern "C" long long calc(long long x);

int main() {
    std::set_terminate([] {
        std::cout << "terminate" << std::endl;
        std::_Exit(3);
    });
    long long x;
    if (!(std::cin >> x)) return 1;
    try {
        std::cout << calc(x) << '\n';
    } catch (const std::exception& e) {
        std::cout << "caught: " << e.what() << '\n';
    }
    return 0;
}
