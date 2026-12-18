// Зсуви й ділення на 2 для одного числа.
#include <iostream>

extern "C" void calc(long long a, long long* r);

int main() {
    long long a, r[4];
    if (!(std::cin >> a)) return 1;
    calc(a, r);
    std::cout << "a = " << a << ": shl 3 = " << r[0] << ", shr 1 = " << r[1]
              << ", sar 1 = " << r[2] << ", idiv 2 = " << r[3] << '\n';
    return 0;
}
