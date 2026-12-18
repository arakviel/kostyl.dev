#include <iostream>

extern "C" double calc(double radius);

int main() {
    double r;
    if (!(std::cin >> r)) return 1;
    std::cout << calc(r) << '\n';
    return 0;
}
