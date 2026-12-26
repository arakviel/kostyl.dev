"""usage: python3 -I narrate.py <project-folder>

Speaks build/lines.json with the local VoiceStudio narrator, reusing the request code of
tools/hyperframes/_tools/tts_voicestudio.py. Takes are cached by text.
"""
import difflib, hashlib, json, os, subprocess, sys, tempfile
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[4] / "tools/hyperframes/_tools"))
from tts_voicestudio import NAME, SPEED, TAKES, profile_id, request, words  # noqa: E402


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


def speak(text, profile):
    best = None
    for _ in range(TAKES):
        wav = request("/generate", {"text": text, "language": "uk", "profile_id": profile, "num_step": 32,
                                    "speed": SPEED})
        if wav[:4] != b"RIFF":
            sys.exit(f"/generate did not return WAV: {wav[:200]!r}")
        heard = json.loads(request("/v1/audio/transcriptions", {"language": "uk"},
                                   {"file": ("take.wav", wav)}))["text"].strip()
        score = difflib.SequenceMatcher(None, words(text), words(heard)).ratio()
        if best is None or score > best[0]:
            best = (score, wav, heard)
        if score == 1.0:
            break
    return best


def main():
    build = Path(sys.argv[1]).resolve() / "build"
    lines = json.loads((build / "lines.json").read_text())
    takes = build / "vo"
    takes.mkdir(exist_ok=True)
    profile = profile_id()
    result = []
    for number, line in enumerate(lines, 1):
        key = hashlib.sha1(f"{NAME}|{SPEED}|{line['speak']}".encode()).hexdigest()[:12]
        wav, info = takes / f"{key}.wav", takes / f"{key}.json"
        if not (wav.exists() and info.exists()):
            score, audio, heard = speak(line["speak"], profile)
            trim(audio, wav)
            timed = json.loads(request(
                "/v1/audio/transcriptions",
                {"language": "uk", "response_format": "verbose_json", "timestamp_granularities[]": "word"},
                {"file": ("take.wav", wav.read_bytes())},
            ))
            duration = float(subprocess.check_output(
                ["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(wav)]))
            info.write_text(json.dumps({"match": round(score, 2), "heard": heard, "duration": duration,
                                        "words": timed.get("words", [])}, ensure_ascii=False))
        data = json.loads(info.read_text())
        result.append({"file": f"vo/{wav.name}", **data})
        print(f"{number:2} {data['duration']:5.1f}s match={data['match']:.2f} {data['heard']}", flush=True)
    (build / "narration.json").write_text(json.dumps(result, ensure_ascii=False, indent=1))
    print("speech total", round(sum(item["duration"] for item in result), 1), "s")


if __name__ == "__main__":
    main()
