#include <iostream>

struct Order {
    int price;          // ціна одиниці
    int count;          // кількість
    long long discount; // знижка на замовлення
};

extern "C" long long calc(const Order* order);

int main() {
    Order order{};
    if (!(std::cin >> order.price >> order.count >> order.discount)) return 1;
    std::cout << calc(&order) << '\n';
    return 0;
}
