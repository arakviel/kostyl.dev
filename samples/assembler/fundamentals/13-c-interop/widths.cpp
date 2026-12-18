#include <iostream>

extern "C" long long raw(int x);
extern "C" long long calc(int x);

int main() {
    int x;
    if (!(std::cin >> x)) return 1;
    std::cout << "raw " << raw(x) << ", movsxd " << calc(x) << '\n';
    return 0;
}
