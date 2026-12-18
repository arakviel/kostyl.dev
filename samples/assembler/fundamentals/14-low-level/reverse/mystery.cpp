// Функція для вправи зі зворотної інженерії: що вона обчислює?
extern "C" unsigned mystery(const unsigned char* data, unsigned n) {
    unsigned h = 5381;
    for (unsigned i = 0; i < n; ++i)
        h = h * 33 + data[i];
    return h;
}
