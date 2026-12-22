using System.IO;
using Unity.InferenceEngine;
using UnityEditor;
using UnityEngine;

// Mirror > Compress Emotion Model: stores the model's weights in 8 bits (about 499 MB to 125 MB).
// Put the downloaded model at Assets/ModelSource/goemotions.onnx first. That folder is outside
// Resources, so the full-size model is not packed into builds.
public static class MirrorModelCompressor
{
    public const string Source = "Assets/ModelSource/goemotions.onnx";
    public const string Output = "Assets/Resources/ReflectionML/goemotions_u8.sentis";

    [MenuItem("Mirror/Compress Emotion Model")]
    public static void Compress()
    {
        var asset = AssetDatabase.LoadAssetAtPath<ModelAsset>(Source);
        if (asset == null)
        {
            Debug.LogError($"MirrorModelCompressor: put the downloaded model at {Source} first.");
            return;
        }
        Model model = ModelLoader.Load(asset);
        ModelQuantizer.QuantizeWeights(QuantizationType.Uint8, ref model);
        ModelWriter.Save(Output, model);
        AssetDatabase.Refresh();
        Debug.Log($"MirrorModelCompressor: saved {Output} ({new FileInfo(Output).Length / 1000000} MB).");
    }
}
