"""Download the GoEmotions model from Hugging Face into ML/models/goemotions (git-ignored)."""
import urllib.request
from pathlib import Path

URL = "https://huggingface.co/SamLowe/roberta-base-go_emotions-onnx/resolve/90ee0c1c4796d370e68968687b8ba51fc11224f4/onnx/"
MODEL_DIR = Path(__file__).parent / "models" / "goemotions"


def main():
    MODEL_DIR.mkdir(parents=True, exist_ok=True)
    for name in ["config.json", "tokenizer.json", "model.onnx"]:
        target = MODEL_DIR / name
        if target.exists():
            continue
        print("Downloading", name)
        partial = target.with_name(name + ".part")  # so a stopped download is not mistaken for a whole one
        urllib.request.urlretrieve(URL + name, partial)
        partial.replace(target)


if __name__ == "__main__":
    main()
