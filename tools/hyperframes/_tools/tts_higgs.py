"""usage: tts_higgs.py <outdir> "<line 1>" "<line 2>" ...
Synthesizes Ukrainian lines into <outdir>/l1.wav ... with the site's narrator voice on Higgs TTS 3 (mlx-audio, local).
Run with the venv of /Users/arakviel/Work/higgs-tts. Every take is transcribed by VoiceStudio (must be running);
takes are repeated until the match is good enough, and the closest one is kept. [pause 800ms] inserts silence.
Env: VOICESTUDIO_URL (http://127.0.0.1:3900), HIGGS_TAKES (3), HIGGS_GOOD (0.9), HIGGS_TEMPO (1.2).
Licence: Boson Creator Use Grant - every published video must credit Higgs Audio (see SKILL.md §1.9).
"""
import difflib, json, os, re, subprocess, sys, tempfile
from pathlib import Path

import mlx.core as mx
import numpy as np
import soundfile as sf
from mlx_audio.tts.utils import load_model

MODEL = "bosonai/higgs-tts-3-4b"
URL = os.environ.get("VOICESTUDIO_URL", "http://127.0.0.1:3900")
TAKES = int(os.environ.get("HIGGS_TAKES", "3"))
GOOD = float(os.environ.get("HIGGS_GOOD", "0.9"))
TEMPO = float(os.environ.get("HIGGS_TEMPO", "1.2"))
VOICE = Path(__file__).resolve().parents[3] / ".agents/skills/college-videos/voice/kostyl-ua-narrator.wav"
PAUSE = re.compile(r"\[pause (\d+)ms\]")


def words(text):
    return re.sub(r"[^а-яіїєґa-z0-9 ]", "", PAUSE.sub(" ", text.lower())).split()


def transcribe(path):
    out = subprocess.run(["curl", "-sf", "-F", f"file=@{path}", "-F", "language=uk", f"{URL}/v1/audio/transcriptions"],
                         capture_output=True, text=True)
    if out.returncode:
        sys.exit(f"VoiceStudio is not reachable at {URL}. Start the VoiceStudio app.")
    return json.loads(out.stdout)["text"].strip()


def synthesize(model, text, ref_text, path):
    """Speak the text, with silence for pause markers, then apply the tempo."""
    chunks, rate = [], 24000
    for i, part in enumerate(PAUSE.split(text)):
        if i % 2:  # milliseconds; stretched by TEMPO so that atempo gives the requested length
            chunks.append(np.zeros(int(rate * int(part) / 1000 * TEMPO), dtype=np.float32))
        elif part.strip():
            for r in model.generate(text=part.strip(), ref_audio=str(VOICE), ref_text=ref_text):
                rate = r.sample_rate
                chunks.append(np.array(r.audio, dtype=np.float32))
    with tempfile.NamedTemporaryFile(suffix=".wav") as raw:
        sf.write(raw.name, np.concatenate(chunks), rate)
        subprocess.run(["ffmpeg", "-y", "-loglevel", "error", "-i", raw.name, "-af", f"atempo={TEMPO}", str(path)], check=True)


def main():
    outdir, lines = Path(sys.argv[1]), sys.argv[2:]
    outdir.mkdir(parents=True, exist_ok=True)
    transcribe(VOICE)  # fail before the slow model load if VoiceStudio is down
    model = load_model(MODEL)
    ref_text = VOICE.with_suffix(".txt").read_text().strip()
    for i, line in enumerate(lines, 1):
        best = None
        with tempfile.TemporaryDirectory() as tmp:
            for take in range(TAKES):
                mx.random.seed(42 + take)
                path = Path(tmp) / f"{take}.wav"
                synthesize(model, line, ref_text, path)
                heard = transcribe(path)
                score = difflib.SequenceMatcher(None, words(line), words(heard)).ratio()
                if best is None or score > best[0]:
                    best = (score, path.read_bytes(), heard)
                if score >= GOOD:
                    break
        (outdir / f"l{i}.wav").write_bytes(best[1])
        print(f"ok {i} match={best[0]:.2f} heard: {best[2]}", flush=True)


if __name__ == "__main__":
    main()
