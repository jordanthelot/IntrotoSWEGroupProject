# Measurements

How the numbers for the emotion model and the faster start were produced. All of them come from the
Unity editor (6000.5.1f1) on an Apple M5 Mac, not from a built game.

## Model compression: 499 MB to 125 MB

The model's weights are stored in 8 bits instead of 32
([MirrorModelCompressor.cs](../Assets/Editor/MirrorModelCompressor.cs)).

To reproduce: build the model (see [README.md](README.md)), run **Mirror > Compress Emotion Model**,
then **Mirror > Compare Emotion Models**
([MirrorModelComparison.cs](../Assets/Editor/MirrorModelComparison.cs)). It scores the 60 sentences in
[evaluation/sentences.txt](evaluation/sentences.txt) with both models.

| | Full size | 8-bit |
|---|---|---|
| File size | 499 MB | 125 MB (75% smaller) |
| Median time per answer (three runs) | 12.5 to 13.1 ms | 21.1 to 21.9 ms |

- Same tone (positive, neutral or negative) for 60 of 60 sentences.
- Same top emotion for 59 of 60.
- Emotion scores differ by 0.0011 on average and 0.0605 at most.

What this does not show:

- **Accuracy.** It shows that the two models agree, not that either one reads a player correctly. The
  sentences were written for this check and have no correct answers attached.
- **Speed.** The smaller model is slower per answer here. Memory use was not measured.

16-bit weights were also tried: 250 MB, the same tone for 60 of 60, but about 54 ms per answer.

## Time to play: an estimated 92% shorter for a returning player

"Time to play" runs from launch until the player can control their character. App startup and loading
the first scene are left out of both sides. "Before" is the game with its login screen, main menu and
character selection. "After" goes straight to gameplay with the saved session and character.

Machine times were measured. **Click and typing times were not**: they use the Keystroke-Level Model, a
standard estimate (think 1.35 s, point 1.1 s, click 0.2 s, keystroke 0.28 s, move a hand to the keyboard
0.4 s), so one click costs 2.65 s.

| Returning player (seconds) | Before | After |
|---|---|---|
| Restore session (measured) | 0.207 | 0.207 |
| Main menu load (measured) | 0.204 | skipped |
| Click Play (estimated) | 2.65 | skipped |
| Character selection load (measured) | 0.147 | skipped |
| Click a character (estimated) | 2.65 | skipped |
| Gameplay load (measured) | 0.175 | 0.175 |
| Pause while the model loads (measured) | none | 0.111 |
| **Total** | **6.033** | **0.493** |

(6.033 − 0.493) ÷ 6.033 = **91.8%**

How far to trust it:

- Almost all of the saving is the two removed clicks. Counting machine time only, it is about 33%.
- It stays at 90% or more if each removed click took at least about 2.1 s.
- The pause is the middle of three runs. The slowest run, 0.340 s, would give 88%.
- The times were taken with the full-size model, before compression.
- A stopwatch test with real players on a built game has not been done.

For a first-time player the same method gives 98% (31.0 s to 0.5 s), mostly because typing an email and
password is no longer required. That figure also assumes 2 s for each of two browser pages, and reuses the
measured guest sign-in time for account sign-in.
