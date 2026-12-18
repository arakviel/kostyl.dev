#!/usr/bin/env bash
# Збирає й запускає всі NASM-приклади на справжньому x86-64 і записує кроки GDB.
cd "$(dirname "$0")/../samples"; root=$PWD; out=$(mktemp -d); failed=0
nasm -v; g++ --version | head -1; gdb --version | head -1
for main in $(find "$root" -name main.cpp | sort); do
  lesson=${main%/main.cpp}
  cd "$out"
  for asm in "$lesson"/nasm/*.asm "$lesson"/tasks/nasm/*.asm "$lesson"/practice/nasm/*.asm; do
    [ -e "$asm" ] || continue
    n=$(basename "$asm" .asm); echo "=== ${lesson##*/}/$n"
    cpp=$main; [ -e "$lesson/$n.cpp" ] && cpp="$lesson/$n.cpp"   # власна програма-оболонка для цього файлу
    nasm -f elf64 -g -F dwarf "$asm" -o "$n.o" && g++ -g "$cpp" "$n.o" -o "$n" || { failed=$((failed+1)); continue; }
    list="$lesson/inputs.txt"
    case "$asm" in */practice/*) [ -e "$lesson/practice/inputs.txt" ] && list="$lesson/practice/inputs.txt" ;; esac
    [ -e "$lesson/$n.inputs.txt" ] && list="$lesson/$n.inputs.txt"
    while read -r in; do echo "$in -> $(echo "$in" | ./"$n")"; done < "$list"
  done
  for asm in "$lesson"/nasm/*.asm; do
    echo "=== listing $(basename "$asm")"; nasm -f elf64 -l out.lst "$asm" -o listing.o; cat out.lst
  done
  if [ -e "$lesson/trace-inputs.txt" ]; then
    nasm -f elf64 -g -F dwarf "$lesson/nasm/calc.asm" -o calc.o && g++ -g "$main" calc.o -o calc
    echo "=== gdb"; head -1 "$lesson/trace-inputs.txt" > in.txt
    gdb -q -batch -ex 'set disassembly-flavor intel' -ex 'break calc' -ex 'run < in.txt' \
      -ex 'info registers eflags' -ex stepi -ex 'info registers eflags' -ex stepi -ex 'info registers eflags' \
      -ex stepi -ex 'x/i $pc' -ex 'info registers rax eflags' -ex continue ./calc
    echo "=== trace"
    while read -r input; do
      echo "$input" > in.txt; args=(-ex 'break calc' -ex 'run < in.txt')
      for _ in 1 2 3 4; do args+=(-ex 'printf "TRACE nasm %lu %lu %lu %lu\n", $rax, $rdi, $rsi, $rdx' -ex 'info registers eflags' -ex stepi); done
      echo "INPUT $input"; gdb -q -batch "${args[@]}" ./calc | grep -E '^(TRACE|eflags)'
    done < "$lesson/trace-inputs.txt"
  fi
  if [ -e "$lesson/nasm/vars.asm" ]; then
    echo "=== memory"; nasm -f elf64 -g -F dwarf "$lesson/nasm/vars.asm" -o vars.o && g++ -g "$main" vars.o -o vars
    echo "0 0 0" > in.txt
    gdb -q -batch -ex 'break calc' -ex 'run < in.txt' -ex 'x/15xb &delta' -ex 'x/1dg &total' \
      -ex 'x/1dh &year' -ex stepi -ex 'p $rax' -ex 'p/x $rax' -ex continue ./vars
    args=(-ex 'break calc' -ex 'run < in.txt')
    for _ in 1 2 3 4 5 6 7; do args+=(-ex 'printf "VARS nasm %lu %lu\n", $rax, $rdx' -ex stepi); done
    gdb -q -batch "${args[@]}" ./vars | grep '^VARS'
  fi
  for s in "$lesson"/arm64/*.s; do
    [ -e "$s" ] || continue
    n=$(basename "$s" .s); echo "=== arm64/$n"
    aarch64-linux-gnu-g++ -static "$main" "$s" -o arm || { failed=$((failed+1)); continue; }
    echo "5 7 2 -> $(echo '5 7 2' | qemu-aarch64 ./arm)"
    aarch64-linux-gnu-as "$s" -o arm.o && aarch64-linux-gnu-objdump -d arm.o
  done
  for asm in "$lesson"/errors/nasm/*.asm; do
    echo "=== errors/$(basename "$asm")"; cp "$asm" bad.asm; rm -f bad
    nasm -f elf64 bad.asm -o bad.o && g++ "$main" bad.o -o bad 2>&1
    [ -x bad ] && echo "run -> $(echo '5 7 2' | ./bad)"
  done
  if [ -e "$lesson/errors/no-extern.cpp" ]; then
    echo "=== errors/no-extern.cpp"; nasm -f elf64 "$lesson/nasm/calc.asm" -o calc.o; g++ "$lesson/errors/no-extern.cpp" calc.o -o bad 2>&1
  fi
done
# trace.list: ім'я;вхід;кількість кроків;регістри через кому;скільки QWORD стека показати
for list in $(find "$root" -name trace.list | sort); do
  lesson=${list%/trace.list}; cd "$out"
  while IFS=';' read -r n input steps regs stack; do
    case "$n" in ''|'#'*) continue ;; esac
    cpp="$lesson/$n.cpp"; [ -e "$cpp" ] || cpp="$lesson/main.cpp"
    nasm -f elf64 -g -F dwarf "$lesson/nasm/$n.asm" -o "$n.o" && g++ -g "$cpp" "$n.o" -o "$n" || { failed=$((failed+1)); continue; }
    echo "$input" > in.txt; args=(-ex 'break calc' -ex 'run < in.txt')
    show=()
    IFS=',' read -ra names <<< "$regs"
    for r in "${names[@]}"; do
      if [ "$r" = efl ]; then show+=(-ex 'info registers eflags'); else show+=(-ex "printf \"$r=%016lx\\n\", \$$r"); fi
    done
    [ "${stack:-0}" -gt 0 ] && show+=(-ex "x/${stack}gx \$rsp")
    args+=("${show[@]}")
    for _ in $(seq "$steps"); do args+=(-ex stepi "${show[@]}"); done
    echo "=== trace ${lesson##*/}/$n [$input]"
    gdb -q -batch "${args[@]}" "./$n" | grep -E '^([a-z0-9]+=|eflags|0x[0-9a-f]+.*:)' | sed "s/^/TRACE|nasm|$n|$input|/"
  done < "$list"
done
[ $failed -eq 0 ]
