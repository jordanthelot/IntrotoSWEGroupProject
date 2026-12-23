# Creates the model files Unity needs, without installing Python on your computer.
#   From the repository root:
#   docker build -t mirror-model ML
#   docker run --rm -v "$PWD":/repo mirror-model

# Start from a small Linux image that already has Python
FROM python:3.12-slim

# Don't leave __pycache__ folders in your repository
ENV PYTHONDONTWRITEBYTECODE=1

# Install the libraries first, so Docker reuses this step until requirements.txt changes
COPY requirements.txt /tmp/requirements.txt
RUN pip install --no-cache-dir -r /tmp/requirements.txt

# Your repository is connected here by "docker run -v"
WORKDIR /repo/ML

# Download the model if it is missing, then write the Unity files
CMD ["sh", "-c", "python download_model.py && python export_unity_assets.py"]
