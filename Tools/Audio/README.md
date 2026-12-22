# RELAY audio

The Unity project includes rendered WAVs. To reproduce them with Python 3.12, NumPy and SciPy, run `python music.py`, `python foley.py` and `python preview.py` from this directory. The preview is an illustrative 40-second mix. Unity applies the player's actual mix, pitch variation, combat intensity and transitions during play.

Each 32-bar score has a synchronized eight-bar percussion stem. Cinder Line runs at 120 BPM, Night Current at 100, Blast Furnace at 144 and White Silence at 96. The separate ambience loops run for 23.5 seconds so that trains, rain, machinery and high winds drift relative to the beat.

The score, drive and world WAVs go into Assets/Relay/Resources/Score. The short clips go into Assets/Relay/Resources/ScoreFX. Keep the existing .meta files. The original renders use 32 kHz PCM. Unity uses compressed loops and decompresses the short effects on load.
