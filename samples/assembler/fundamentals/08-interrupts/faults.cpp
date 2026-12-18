// Оболонка, яка перехоплює винятки процесора: SEH у Windows, сигнали в Linux.
#include <cstdio>
#include <iostream>
#ifdef _WIN32
#include <windows.h>
#else
#include <csetjmp>
#include <csignal>
#include <cstring>
#endif

extern "C" long long calc(long long a, long long b, long long c);

#ifdef _WIN32

void run(long long a, long long b, long long c) {
    __try {
        long long result = calc(a, b, c);
        std::printf("result %lld\n", result);
    } __except (EXCEPTION_EXECUTE_HANDLER) {
        std::printf("exception 0x%08lX\n", GetExceptionCode());
    }
}

#else

static sigjmp_buf back;
static volatile sig_atomic_t last_signal, last_code;

static void handler(int signal, siginfo_t* info, void*) {
    last_signal = signal;
    last_code = info->si_code;
    siglongjmp(back, 1);                    // повернутися в run, а не в calc
}

void run(long long a, long long b, long long c) {
    struct sigaction action {};
    action.sa_sigaction = handler;
    action.sa_flags = SA_SIGINFO;
    for (int signal : {SIGFPE, SIGSEGV, SIGILL, SIGTRAP})
        sigaction(signal, &action, nullptr);

    if (sigsetjmp(back, 1) == 0) {
        long long result = calc(a, b, c);
        std::printf("result %lld\n", result);
    } else {
        std::printf("signal %d (%s), code %d\n", static_cast<int>(last_signal),
                    strsignal(last_signal), static_cast<int>(last_code));
    }
}

#endif

int main() {
    long long a, b, c;
    if (!(std::cin >> a >> b >> c)) return 1;
    run(a, b, c);
    return 0;
}
