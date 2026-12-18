# Makefile треку NASM. Рядки з командами починаються з табуляції
AS       = nasm
ASFLAGS  = -f elf64 -g -F dwarf
CXX      = g++
CXXFLAGS = -g -Wall
LDFLAGS  =

OBJECTS  = build/app.o build/sum.o build/mean.o

build/app: $(OBJECTS)
	$(CXX) $(OBJECTS) -o $@ $(LDFLAGS) -Wl,-Map=build/app.map

build/app.o: app.cpp | build
	$(CXX) $(CXXFLAGS) -c $< -o $@

build/%.o: nasm/%.asm | build
	$(AS) $(ASFLAGS) -l build/$*.lst $< -o $@

build:
	mkdir -p build

run: build/app
	./build/app

clean:
	rm -rf build

.PHONY: run clean
