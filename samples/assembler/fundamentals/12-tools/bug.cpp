// Масив і число limit лежать у пам'яті поруч
#include <iostream>

extern "C" void twice(long long* items, long long count);

struct Order
{
    long long items[4];
    long long limit;        // функція twice не повинна його чіпати
};

int main()
{
    Order order{};
    order.limit = 100;

    long long count = 0;
    while (count < 4 && std::cin >> order.items[count])
        ++count;

    twice(order.items, count);

    for (long long i = 0; i < count; ++i)
        std::cout << order.items[i] << ' ';
    std::cout << "| limit=" << order.limit << '\n';
}
