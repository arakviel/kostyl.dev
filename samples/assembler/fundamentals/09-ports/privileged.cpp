// Пробує виконати привілейовану інструкцію з програми користувача й показує, чим це закінчується.
#include <cstdio>

extern "C" long long calc(long long port, long long what, long long c);

#ifdef _WIN32
#include <windows.h>

static void attempt(long long port, long long what) {
    __try {
        long long result = calc(port, what, 0);
        std::printf("done, result %lld\n", result);
    } __except (EXCEPTION_EXECUTE_HANDLER) {
        std::printf("exception %08lX\n", GetExceptionCode());
    }
}
#else
#include <csignal>
#include <cstdlib>
#include <unistd.h>

static void on_signal(int number) {
    const char* text = number == SIGSEGV ? "signal SIGSEGV\n" : "other signal\n";
    write(STDOUT_FILENO, text, number == SIGSEGV ? 15 : 13);
    _exit(0);
}

static void attempt(long long port, long long what) {
    std::signal(SIGSEGV, on_signal);
    long long result = calc(port, what, 0);
    std::printf("done, result %lld\n", result);
}
#endif

int main() {
    long long port, what, c;
    if (std::scanf("%lld %lld %lld", &port, &what, &c) != 3) return 1;
    attempt(port, what);
    return 0;
}
