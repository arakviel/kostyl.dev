#include <iostream>

// cl без оптимізації записує параметри sum4 у тіньовий простір
extern "C" long long sum4(long long a, long long b, long long c, long long d) {
    return a + b + c + d;
}

extern "C" long long calc();
extern "C" long long broken();

int main() {
    std::cout << "calc " << calc() << ", broken " << broken() << '\n';
    return 0;
}
