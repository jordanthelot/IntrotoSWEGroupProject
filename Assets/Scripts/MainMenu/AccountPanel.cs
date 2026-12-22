using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.UI;

// PBI 3: what the main menu's Account button opens.
public static class AccountPanel
{
    private const string Name = "AccountPanel";

    public static async void Show()
    {
        if (GameObject.Find(Name) != null) return;

        var root = new GameObject(Name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // Dims the menu and stops clicks reaching it.
        Box(root.transform, new Vector2(4000f, 4000f), Vector2.zero, new Color(0f, 0f, 0f, 0.6f));
        Transform card = Box(root.transform, new Vector2(800f, 420f), Vector2.zero, Color.white).transform;

        Label(card, "Account", 48f, new Vector2(0f, 140f), new Vector2(740f, 70f));
        TMP_Text details = Label(card, "Loading...", 28f, new Vector2(0f, 20f), new Vector2(740f, 160f));

        Image close = Box(card, new Vector2(220f, 70f), new Vector2(0f, -140f), new Color(0.2f, 0.4f, 0.8f));
        close.gameObject.AddComponent<Button>().onClick.AddListener(() => Object.Destroy(root));
        Label(close.transform, "Close", 30f, Vector2.zero, new Vector2(220f, 70f)).color = Color.white;

        string text = await Describe();
        if (details != null) details.text = text; // null if closed while loading
    }

    private static async System.Threading.Tasks.Task<string> Describe()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized || !AuthenticationService.Instance.IsSignedIn)
            return "Not signed in.";

        IAuthenticationService auth = AuthenticationService.Instance;
        string kind = "Signed in";
        try
        {
            PlayerInfo info = await auth.GetPlayerInfoAsync();
            kind = info.Identities == null || info.Identities.Count == 0
                ? "Playing as a guest. Progress stays on this device."
                : "Signed in with a Unity account.";
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"AccountPanel: could not read player info: {ex.Message}");
        }
        return $"{kind}\n\nPlayer ID: {auth.PlayerId}";
    }

    private static Image Box(Transform parent, Vector2 size, Vector2 position, Color color)
    {
        var image = new GameObject("Box", typeof(RectTransform)).AddComponent<Image>();
        image.rectTransform.SetParent(parent, false);
        image.rectTransform.sizeDelta = size;
        image.rectTransform.anchoredPosition = position;
        image.color = color;
        return image;
    }

    private static TMP_Text Label(Transform parent, string text, float fontSize, Vector2 position, Vector2 size)
    {
        var label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(parent, false);
        label.rectTransform.sizeDelta = size;
        label.rectTransform.anchoredPosition = position;
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        label.raycastTarget = false;
        return label;
    }
}
