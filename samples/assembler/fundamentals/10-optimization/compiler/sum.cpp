// Функції на C++, щоб подивитися, який код із них робить компілятор.
extern "C" int cpp_sum(const int* items, long long count) {
    int sum = 0;
    for (long long i = 0; i < count; ++i) sum += items[i];
    return sum;
}

extern "C" unsigned long long cpp_tenth(unsigned long long x) {
    return x / 10;
}

extern "C" long long cpp_scaled(const long long* items, long long count, long long total, long long parts) {
    long long sum = 0;
    for (long long i = 0; i < count; ++i) sum += items[i] * (total / parts);
    return sum;
}

extern "C" void cpp_unused(const int* items, long long count) {
    int sum = 0;                                    // результат нікому не потрібен
    for (long long i = 0; i < count; ++i) sum += items[i];
}
