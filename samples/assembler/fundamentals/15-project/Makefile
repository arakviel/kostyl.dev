# Makefile треку NASM. Рядки з командами починаються з табуляції
AS       = nasm
ASFLAGS  = -f elf64 -g -F dwarf
CXX      = g++
CXXFLAGS = -g -Wall -Wextra -std=c++17
BUILD   ?= build

# Модулі можна підмінити: make RLE=bugs/nasm/rle-nocheck.asm BUILD=build/bug
RLE     ?= nasm/rle.asm
ADLER   ?= nasm/adler.asm
PACK    ?= nasm/pack.asm

ASMOBJ   = $(BUILD)/rle.o $(BUILD)/adler.o $(BUILD)/pack.o

all: $(BUILD)/rlebox $(BUILD)/tests $(BUILD)/repro

$(BUILD)/rlebox: main.cpp $(ASMOBJ) rlebox.h
	$(CXX) $(CXXFLAGS) main.cpp $(ASMOBJ) -o $@

$(BUILD)/tests: tests.cpp reference.cpp $(ASMOBJ) rlebox.h reference.h
	$(CXX) $(CXXFLAGS) tests.cpp reference.cpp $(ASMOBJ) -o $@

$(BUILD)/repro: repro.cpp $(ASMOBJ) rlebox.h
	$(CXX) $(CXXFLAGS) repro.cpp $(ASMOBJ) -o $@

$(BUILD)/rle.o: $(RLE) | $(BUILD)
	$(AS) $(ASFLAGS) -l $(BUILD)/rle.lst $< -o $@

$(BUILD)/adler.o: $(ADLER) | $(BUILD)
	$(AS) $(ASFLAGS) -l $(BUILD)/adler.lst $< -o $@

$(BUILD)/pack.o: $(PACK) | $(BUILD)
	$(AS) $(ASFLAGS) -l $(BUILD)/pack.lst $< -o $@

$(BUILD):
	mkdir -p $(BUILD)

test: $(BUILD)/tests
	./$(BUILD)/tests

# Розв'язок завдання 1: окремий модуль і власна перевірка
$(BUILD)/runs.o: tasks/nasm/runs.asm | $(BUILD)
	$(AS) $(ASFLAGS) -l $(BUILD)/runs.lst $< -o $@

$(BUILD)/runs: tasks/runs_test.cpp reference.cpp $(BUILD)/runs.o
	$(CXX) $(CXXFLAGS) tasks/runs_test.cpp reference.cpp $(BUILD)/runs.o -o $@

tasks: $(BUILD)/runs
	./$(BUILD)/runs

clean:
	rm -rf build

.PHONY: all test tasks clean
