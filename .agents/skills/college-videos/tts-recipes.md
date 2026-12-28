# Voice-over recipes

The default is **Higgs TTS 3 «Kostyl UA Narrator»** (`SKILL.md` §1.9; script `tools/hyperframes/_tools/tts_higgs.py`); use another option only when the author asks for it. Every recipe must end with `assets/vo/l1.wav … lN.wav` in the project, loudness-normalised (`ffmpeg -af loudnorm=I=-16:TP=-1.5:LRA=7 -ar 44100 -ac 1`), and a printout of each line's duration and inner pauses (`ffmpeg -i l.wav -af silencedetect=noise=-32dB:d=0.1 -f null -`).

## VoiceStudio OmniVoice (fallback; default until 2026-12-26)
- Scripts: `tools/hyperframes/_tools/tts_voicestudio.py` and `new_video_voicestudio.sh`; usage and text rules are in `SKILL.md` §1.9. Standard library only, no API key, nothing leaves the machine.
- Engine OmniVoice (`k2-fsa/OmniVoice`) on Apple MPS, 24 kHz mono output; about 5–10 s of generation per take of a short line.
- Voice origin (since 2026-12-26): speaker Mykyta from [speech-uk/opentts-mykyta](https://huggingface.co/datasets/speech-uk/opentts-mykyta) (Apache-2.0; credit the source), two dataset clips joined into `voice/kostyl-ua-narrator.wav` (tracked in git). Speed 1.25. Videos made before this date use the earlier synthetic voice.
- `num_step` 32 is noticeably cleaner than the default 16 (16 garbles short words such as «не повинен»).

## Higgs TTS 3 (default since 2026-12-26)
- Model `bosonai/higgs-tts-3-4b` (about 17 GB in the Hugging Face cache) with `mlx-audio` 0.6.13 and `torch` (needed to load the codec). 24 kHz; `atempo=1.2`.
- Rebuild the venv: `cd /Users/arakviel/Work/higgs-tts && uv venv --python 3.12 .venv && uv pip install --python .venv/bin/python -r requirements.lock`.
- Licence: Boson Higgs TTS 3 Research and Non-Commercial License with a Creator Use Grant; credit required in each published video's description.

## Local StyleTTS2-ukrainian (used for the CNN module)
- Script: `tools/hyperframes/_tools/tts_local.py "<voice>" <outdir> "<line 1>" "<line 2>" …`; wrapper `_tools/new_video.sh <id> "<line>" …` also creates the project and copies music/SFX.
- Model `patriotyk/styletts2_ukrainian_multispeaker`; voice files `voices/<name>.pt` from the HF Space `patriotyk/styletts2-ukrainian` (the user picked «Вʼячеслав Дудко», apostrophe U+02BC); speed 1.12; CPU is fine.
- Stress is marked with `+` after the vowel ("ев+ал") only for ambiguous words; numbers are spelled out in words.
- The venv is built in the session scratchpad and may be gone. Rebuild: `uv venv --python 3.11 <scratch>/tts-venv && <scratch>/tts-venv/bin/pip install torch==2.8.0 styletts2-inference ukrainian-word-stress ipa-uk soundfile huggingface_hub`, then run with `TTS_PY=<scratch>/tts-venv/bin/python`.
- The public HF Space's ZeroGPU quota runs out for free users; running the model locally avoids it.

## Other options (only on request; none is preinstalled)
- **Hosted TTS** (HeyGen and others): load the `media-use` skill; needs the user's key; the audio is sent to the provider, so confirm first.
- **Other local TTS** (Piper, Kokoro, Coqui…): check that the language and voice licence suit the site before installing anything.
- **User-recorded audio:** ask for one file per line (or one file plus line start times); trim silence, normalise, then continue with step 4.
- **No voice:** on-screen text carries the narration; use longer holds (≥ 2.5 s per idea) and the music bed only.

## Music
`_music/bed-ambient.wav` (MusicGen-small ambient, looped with crossfades) is copied to each project as `assets/music/bed.wav` (volume 0.16, fade-in 1.5 s, fade-out 2 s — `make_index.py` writes this). MusicGen-small is CC BY-NC 4.0: credit «Музика: MusicGen (Meta), CC BY-NC 4.0» on the site if it is used (not yet added). A new bed: generate in the TTS venv, loop with crossfades, `loudnorm` to −18 LUFS.
