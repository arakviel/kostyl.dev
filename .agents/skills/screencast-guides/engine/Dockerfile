FROM mcr.microsoft.com/playwright:v1.66.1-noble
RUN apt-get update && apt-get install -y --no-install-recommends ffmpeg xvfb socat fonts-jetbrains-mono fonttools \
  && rm -rf /var/lib/apt/lists/*
# Outfit ships as a variable font; subtitles need ordinary weights.
ADD https://github.com/google/fonts/raw/main/ofl/outfit/Outfit%5Bwght%5D.ttf /tmp/Outfit.ttf
RUN mkdir -p /usr/local/share/fonts/outfit \
  && for w in 400 500 700; do fonttools varLib.instancer /tmp/Outfit.ttf wght=$w --update-name-table -o /usr/local/share/fonts/outfit/Outfit-$w.ttf; done \
  && rm /tmp/Outfit.ttf && fc-cache -f
RUN mkdir /deps && cd /deps && npm init -y >/dev/null && npm i playwright@1.66.1
