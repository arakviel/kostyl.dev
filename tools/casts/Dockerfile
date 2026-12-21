# Образ для запису терміналу: Linux + актуальний git, GNU-утиліти, bash 5.
FROM alpine:edge
RUN apk add --no-cache git bash coreutils less grep findutils tree nano diffutils \
      openssh-client libfaketime util-linux ncurses file man-pages mandoc curl \
 && adduser -D -u 1000 -s /bin/bash iryna
USER iryna
WORKDIR /home/iryna
