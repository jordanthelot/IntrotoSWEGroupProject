using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Unity.InferenceEngine;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

// Mirror > Compare Emotion Models: scores the sentences in ML/evaluation/sentences.txt with the full-size
// and the compressed model, then reports how often they agree and how fast each one is.
// Needs both files: see MirrorModelCompressor.
public static class MirrorModelComparison
{
    private const string Sentences = "ML/evaluation/sentences.txt";

    private class Run
    {
        public List<float[]> scores = new List<float[]>();
        public List<AnswerEmotion> answers = new List<AnswerEmotion>();
        public double medianMs;
    }

    [MenuItem("Mirror/Compare Emotion Models")]
    public static void Compare()
    {
        var full = AssetDatabase.LoadAssetAtPath<ModelAsset>(MirrorModelCompressor.Source);
        var small = AssetDatabase.LoadAssetAtPath<ModelAsset>(MirrorModelCompressor.Output);
        if (full == null || small == null || !File.Exists(Sentences))
        {
            Debug.LogError($"MirrorModelComparison: needs {MirrorModelCompressor.Source}, {MirrorModelCompressor.Output} and {Sentences}.");
            return;
        }

        string[] texts = File.ReadAllLines(Sentences).Where(line => line.Trim().Length > 0).ToArray();
        Run a = Score(full, texts);
        Run b = Score(small, texts);

        int sameTone = 0, sameTop = 0;
        var differences = new List<float>();
        for (int i = 0; i < texts.Length; i++)
        {
            if (a.answers[i].valence == b.answers[i].valence) sameTone++;
            if (a.answers[i].topEmotion == b.answers[i].topEmotion) sameTop++;
            differences.AddRange(a.scores[i].Zip(b.scores[i], (x, y) => Mathf.Abs(x - y)));
        }

        Debug.Log(string.Format(CultureInfo.InvariantCulture,
            "MirrorModelComparison: {0} sentences\n" +
            "size: full {1} MB, compressed {2} MB\n" +
            "same tone: {3}/{0}, same top emotion: {4}/{0}\n" +
            "score difference: mean {5:0.00000}, largest {6:0.0000}\n" +
            "median time per answer: full {7:0.0} ms, compressed {8:0.0} ms",
            texts.Length,
            Math.Round(new FileInfo(MirrorModelCompressor.Source).Length / 1e6),
            Math.Round(new FileInfo(MirrorModelCompressor.Output).Length / 1e6),
            sameTone, sameTop, differences.Average(), differences.Max(), a.medianMs, b.medianMs));
    }

    private static Run Score(ModelAsset model, string[] texts)
    {
        TextAsset Load(string name) => Resources.Load<TextAsset>(ReflectionMLLoader.ResourceFolder + name);
        var tokenizer = RobertaTokenizer.FromText(Load("goemotions_vocab").text, Load("goemotions_merges").text);
        string[] labels = Load("goemotions_labels").text.Replace("\r", "").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

        using var scorer = new InferenceEngineEmotionScorer(model);
        var algorithm = new MLAlgorithm(tokenizer, scorer, labels);
        algorithm.ScoreText(texts[0]); // the first run is slow, so it is not timed

        var run = new Run();
        var times = new List<double>();
        foreach (string text in texts)
        {
            var timer = Stopwatch.StartNew();
            float[] scores = algorithm.ScoreText(text);
            times.Add(timer.Elapsed.TotalMilliseconds);
            run.scores.Add(scores);
            run.answers.Add(algorithm.Summarize(scores));
        }
        times.Sort();
        run.medianMs = (times[(times.Count - 1) / 2] + times[times.Count / 2]) / 2;
        return run;
    }
}
