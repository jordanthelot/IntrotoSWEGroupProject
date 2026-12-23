# Model pipeline (Docker)

The Mirror reads the tone of a player's answer with a RoBERTa model
([SamLowe/roberta-base-go_emotions-onnx](https://huggingface.co/SamLowe/roberta-base-go_emotions-onnx) on Hugging Face,
see [ATTRIBUTION.md](ATTRIBUTION.md)). This container downloads that model and writes the files Unity needs.

## Run it

You need Docker (for example Docker Desktop, or [Colima](https://github.com/abiosoft/colima) on a Mac).
From the repository root:

```bash
docker build -t mirror-model ML
docker run --rm -v "$PWD":/repo mirror-model
```

Then open the project in Unity and run **Mirror > Compress Emotion Model**.

## What it does

1. [download_model.py](download_model.py) downloads the model, tokenizer and labels into `ML/models/` (git-ignored).
2. [export_unity_assets.py](export_unity_assets.py) writes the model into `Assets/ModelSource/`, the tokenizer and
   label files into `Assets/Resources/ReflectionML/`, and the expected results used by the C# tests.

## Why Docker

The script depends on Python and five libraries. With unpinned versions, a fresh install picked up `tokenizers` 1.0.0,
which no longer has a method the script calls, and the export crashed. The container fixes this:

- Library versions are pinned in [requirements.txt](requirements.txt).
- The model is pinned to one Hugging Face revision, so it cannot change underneath us.
- Teammates need Docker, not a Python setup.

## Checked

On an Apple Silicon Mac, the container's tokenizer and label files were identical to the committed ones, and the
model scores in the test data matched within 0.000001.

## Tradeoffs

| Gain | Cost |
|---|---|
| Same Python and library versions for everyone | The image is about 760 MB |
| No Python install | Docker has to be installed, and on a Mac it runs inside a small virtual machine |
| Pinned versions don't break unexpectedly | Updates have to be made by hand |
| One command for the export | Compressing the model is still a manual step in Unity |

The game itself does not use Docker. The model runs inside Unity on the player's device.

How much the compression saves and costs, and how it was checked: [MEASUREMENTS.md](MEASUREMENTS.md).
