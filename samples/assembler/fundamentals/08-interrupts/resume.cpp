// Обробник виправляє причину винятку й дозволяє програмі виконуватися далі.
#include <cstdio>
#include <iostream>
#ifdef _WIN32
#include <windows.h>
#else
#include <csignal>
#include <ucontext.h>
#endif

extern "C" long long calc(long long a, long long b, long long c);
extern "C" unsigned long long fault_address();
extern "C" unsigned long long trap_address();

static long long offset = -1;       // RIP з контексту мінус адреса інструкції

#ifdef _WIN32

static int filter(EXCEPTION_POINTERS* info) {
    CONTEXT* context = info->ContextRecord;             // регістри в момент винятку
    DWORD code = info->ExceptionRecord->ExceptionCode;
    if (code == EXCEPTION_INT_DIVIDE_BY_ZERO) {
        offset = static_cast<long long>(context->Rip - fault_address());
        context->R9 = 1;                                // новий дільник
        return EXCEPTION_CONTINUE_EXECUTION;
    }
    if (code == EXCEPTION_BREAKPOINT) {
        offset = static_cast<long long>(context->Rip - trap_address());
        context->Rip += 1;                              // перестрибнути байт int 3
        return EXCEPTION_CONTINUE_EXECUTION;
    }
    return EXCEPTION_CONTINUE_SEARCH;
}

long long run(long long a, long long b, long long c) {
    __try {
        return calc(a, b, c);
    } __except (filter(GetExceptionInformation())) {
        return 0;
    }
}

#else

static void handler(int signal, siginfo_t*, void* raw) {
    greg_t* registers = static_cast<ucontext_t*>(raw)->uc_mcontext.gregs;
    if (signal == SIGFPE) {
        offset = static_cast<long long>(registers[REG_RIP] - fault_address());
        registers[REG_R9] = 1;                          // новий дільник
    } else {
        offset = static_cast<long long>(registers[REG_RIP] - trap_address());
    }
}

long long run(long long a, long long b, long long c) {
    struct sigaction action {};
    action.sa_sigaction = handler;
    action.sa_flags = SA_SIGINFO;
    sigaction(SIGFPE, &action, nullptr);
    sigaction(SIGTRAP, &action, nullptr);
    return calc(a, b, c);
}

#endif

int main() {
    long long a, b, c;
    if (!(std::cin >> a >> b >> c)) return 1;
    long long result = run(a, b, c);
    std::printf("result %lld, offset %lld\n", result, offset);
    return 0;
}
