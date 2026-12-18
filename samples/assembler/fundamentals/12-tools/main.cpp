// Оболонка: читає числа до кінця вводу та передає масив асемблерній функції
#include <iostream>

extern "C" long long calc(const long long* items, long long count);

int main()
{
    long long items[16];
    long long count = 0;

    while (count < 16 && std::cin >> items[count])
        ++count;

    std::cout << calc(items, count) << '\n';
}
