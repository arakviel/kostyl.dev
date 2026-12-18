#!/usr/bin/env bash
# Збирає hello.efi і запускає його в QEMU з прошивкою OVMF (UEFI).
# Потрібні nasm, qemu-system-x86 та ovmf (Ubuntu: apt install nasm qemu-system-x86 ovmf).
cd "$(dirname "$0")" || exit 1
nasm -f bin hello.asm -o hello.efi || exit 1
ls -l hello.efi
rm -rf esp && mkdir -p esp/EFI/BOOT
cp hello.efi esp/EFI/BOOT/BOOTX64.EFI        # шлях, який прошивка шукає без налаштувань
qemu-system-x86_64 -machine q35 -m 256 -bios /usr/share/ovmf/OVMF.fd \
  -drive format=raw,file=fat:rw:esp -display none -serial stdio -net none \
  -device isa-debug-exit,iobase=0xf4,iosize=4 | tr -d '\r' | sed 's/\x1b\[[0-9;=?]*[a-zA-Z]//g' | grep -a -v '^$'
echo "код виходу QEMU: ${PIPESTATUS[0]}"
