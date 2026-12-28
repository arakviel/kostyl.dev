"""usage: tts_voicestudio.py <outdir> "<line 1>" "<line 2>" ...
Synthesizes Ukrainian lines into <outdir>/l1.wav ... with the site's narrator voice on the local VoiceStudio
backend (must be running). Each line gets TAKES takes; every take is transcribed back and the closest one is kept.
The voice profile is created from .agents/skills/college-videos/voice/ if it does not exist yet.
Env: VOICESTUDIO_URL (http://127.0.0.1:3900), VS_TAKES (3), VS_SPEED (1.25).
"""
import difflib, json, os, re, sys, urllib.error, urllib.request, uuid
from pathlib import Path

URL = os.environ.get("VOICESTUDIO_URL", "http://127.0.0.1:3900")
TAKES = int(os.environ.get("VS_TAKES", "3"))
SPEED = os.environ.get("VS_SPEED", "1.25")
NAME = "Kostyl UA Narrator"
VOICE_DIR = Path(__file__).resolve().parents[3] / ".agents/skills/college-videos/voice"


def request(path, fields=None, files=None):
    data, headers = None, {"X-OmniVoice-Client-Id": "claude"}
    if fields is not None:
        boundary, data = uuid.uuid4().hex, b""
        for key, value in fields.items():
            data += f'--{boundary}\r\nContent-Disposition: form-data; name="{key}"\r\n\r\n{value}\r\n'.encode()
        for key, (filename, content) in (files or {}).items():
            data += (f'--{boundary}\r\nContent-Disposition: form-data; name="{key}"; filename="{filename}"\r\n'
                     f"Content-Type: audio/wav\r\n\r\n").encode() + content + b"\r\n"
        data += f"--{boundary}--\r\n".encode()
        headers["Content-Type"] = f"multipart/form-data; boundary={boundary}"
    try:
        with urllib.request.urlopen(urllib.request.Request(URL + path, data, headers), timeout=900) as r:
            return r.read()
    except urllib.error.HTTPError as e:
        sys.exit(f"VoiceStudio {path}: HTTP {e.code} {e.read().decode(errors='replace')[:300]}")
    except urllib.error.URLError as e:
        sys.exit(f"VoiceStudio is not reachable at {URL} ({e.reason}). Start the VoiceStudio app.")


def profile_id():
    for p in json.loads(request("/profiles")):
        if p["name"] == NAME:
            return p["id"]
    ref = (VOICE_DIR / "kostyl-ua-narrator.wav").read_bytes()
    text = (VOICE_DIR / "kostyl-ua-narrator.txt").read_text().strip()
    made = json.loads(request("/profiles", {"name": NAME, "ref_text": text, "language": "uk", "kind": "clone"},
                              {"ref_audio": ("kostyl-ua-narrator.wav", ref)}))
    return made.get("id") or made["profile_id"]


def words(text):
    text = re.sub(r"\[[^\]]*\]", " ", text.lower())  # [pause 800ms] and other markup is not spoken
    return re.sub(r"[^а-яіїєґa-z0-9 ]", "", text.replace("+", "")).split()


def main():
    outdir, lines = Path(sys.argv[1]), sys.argv[2:]
    outdir.mkdir(parents=True, exist_ok=True)
    pid = profile_id()
    for i, line in enumerate(lines, 1):
        best = None
        for _ in range(TAKES):
            wav = request("/generate", {"text": line, "language": "uk", "profile_id": pid, "num_step": 32,
                                        "speed": SPEED})
            if wav[:4] != b"RIFF":
                sys.exit(f"Line {i}: /generate did not return WAV: {wav[:200]!r}")
            heard = json.loads(request("/v1/audio/transcriptions", {"language": "uk"},
                                       {"file": ("take.wav", wav)}))["text"]
            score = difflib.SequenceMatcher(None, words(line), words(heard)).ratio()
            if best is None or score > best[0]:
                best = (score, wav, heard)
            if score == 1.0:
                break
        (outdir / f"l{i}.wav").write_bytes(best[1])
        print(f"ok {i} match={best[0]:.2f} heard: {best[2].strip()}", flush=True)


if __name__ == "__main__":
    main()
