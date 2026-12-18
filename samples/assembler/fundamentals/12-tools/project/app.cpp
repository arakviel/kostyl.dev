// Читає числа та викликає функції з двох асемблерних модулів
#include <iostream>

extern "C" long long array_sum(const long long* items, long long count);
extern "C" long long array_mean(const long long* items, long long count);

int main()
{
    long long items[16];
    long long count = 0;

    while (count < 16 && std::cin >> items[count])
        ++count;

    std::cout << "sum=" << array_sum(items, count)
              << " mean=" << array_mean(items, count) << '\n';
}
