#include <iostream>

extern "C" long long calc();

int main() {
    std::cout << calc() << '\n';
    return 0;
}
