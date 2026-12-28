"""usage: <higgs venv python> -I narrate.py <project-folder>

Speaks build/lines.json with the site's narrator voice on Higgs TTS 3, reusing tools/hyperframes/_tools/tts_higgs.py.
Takes are cached by text. VoiceStudio must be running: it checks every take and times the words.
"""
import difflib, hashlib, json, subprocess, sys, tempfile
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4] / "tools/hyperframes/_tools"))
import tts_higgs as higgs  # noqa: E402


def trim(wav, target):
    """Cuts the silence around a take and drops its metadata."""
    silence = "silenceremove=start_periods=1:start_threshold=-48dB:start_silence=0.05"
    with tempfile.NamedTemporaryFile(suffix=".wav") as raw:
        raw.write(wav)
        raw.flush()
        subprocess.run(
            ["ffmpeg", "-y", "-loglevel", "error", "-i", raw.name, "-af", f"{silence},areverse,{silence},areverse",
             "-map_metadata", "-1", "-fflags", "+bitexact", "-flags:a", "+bitexact", "-c:a", "pcm_s16le", str(target)],
            check=True,
        )


def speak(model, text, ref_text):
    best = None
    with tempfile.TemporaryDirectory() as tmp:
        for take in range(higgs.TAKES):
            higgs.mx.random.seed(42 + take)
            path = Path(tmp) / f"{take}.wav"
            higgs.synthesize(model, text, ref_text, path)
            heard = higgs.transcribe(path)
            score = difflib.SequenceMatcher(None, higgs.words(text), higgs.words(heard)).ratio()
            if best is None or score > best[0]:
                best = (score, path.read_bytes(), heard)
            if score >= higgs.GOOD:
                break
    return best


def word_times(wav):
    out = subprocess.run(["curl", "-sf", "-F", f"file=@{wav}", "-F", "language=uk", "-F", "response_format=verbose_json",
                          "-F", "timestamp_granularities[]=word", f"{higgs.URL}/v1/audio/transcriptions"],
                         capture_output=True, text=True, check=True)
    return json.loads(out.stdout).get("words", [])


def main():
    build = Path(sys.argv[1]).resolve() / "build"
    lines = json.loads((build / "lines.json").read_text())
    takes = build / "vo"
    takes.mkdir(exist_ok=True)
    higgs.transcribe(higgs.VOICE)  # fail early if VoiceStudio is down
    ref_text = higgs.VOICE.with_suffix(".txt").read_text().strip()
    voice = hashlib.sha1(higgs.VOICE.read_bytes()).hexdigest()[:8]
    model, result = None, []
    for number, line in enumerate(lines, 1):
        key = hashlib.sha1(f"{higgs.MODEL}|{voice}|{higgs.TEMPO}|{line['speak']}".encode()).hexdigest()[:12]
        wav, info = takes / f"{key}.wav", takes / f"{key}.json"
        if not (wav.exists() and info.exists()):
            model = model or higgs.load_model(higgs.MODEL)  # slow: only when a line is not cached
            score, audio, heard = speak(model, line["speak"], ref_text)
            trim(audio, wav)
            duration = float(subprocess.check_output(
                ["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(wav)]))
            info.write_text(json.dumps({"match": round(score, 2), "heard": heard, "duration": duration,
                                        "words": word_times(wav)}, ensure_ascii=False))
        data = json.loads(info.read_text())
        result.append({"file": f"vo/{wav.name}", **data})
        print(f"{number:2} {data['duration']:5.1f}s match={data['match']:.2f} {data['heard']}", flush=True)
    (build / "narration.json").write_text(json.dumps(result, ensure_ascii=False, indent=1))
    print("speech total", round(sum(item["duration"] for item in result), 1), "s")


if __name__ == "__main__":
    main()
