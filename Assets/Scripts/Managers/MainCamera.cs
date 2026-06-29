using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[ExecuteAlways]
public class MainCamera : MonoBehaviour
{
    [SerializeField] private GameObject mainScreen;
    [SerializeField] private GameObject levelScreen;
    [SerializeField] private GameObject HighScorePanel;
    [Header("Optional Runtime Styling")]
    [SerializeField] private bool useAutoPosition = false;
    public TMP_Text[] scoreTexts;

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
    public void Options()
    {

    }
    public void Levels()
    {
        if (mainScreen != null && levelScreen != null)
        {
            mainScreen.SetActive(false);
            levelScreen.SetActive(true);
        }
    }

    public void ShowHighScores()
    {
        HighScorePanel.SetActive(true);

        for (int i = 0; i < scoreTexts.Length; i++)
        {
            int score = PlayerPrefs.GetInt("HighScore" + i, 0);
            scoreTexts[i].text = score.ToString();
        }
    }

    public void HideHighScores()
    {
        HighScorePanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }

    void Start()
    {
        DisableMenuSnowfall();
        StyleMainMenu();
    }

    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            StyleMainMenu();
        }
    }

    private void OnEnable()
    {
        DisableMenuSnowfall();
        if (!Application.isPlaying)
        {
            StyleMainMenu();
        }
    }

    void Update()
    {

    }

    private void StyleMainMenu()
    {
        // Keep the positions, anchors, sizes, and hierarchy arranged in the Canvas.
        // Enable this only when the old code-generated menu layout is desired.
        if (!useAutoPosition || mainScreen == null)
        {
            return;
        }

        TMP_Text gameName = FindText(mainScreen.transform, "GameName");
        if (gameName != null)
        {
            gameName.text = "SNOW BOARDING";
            gameName.fontStyle = FontStyles.Normal;
            gameName.alignment = TextAlignmentOptions.Center;
            gameName.enableAutoSizing = true;
            gameName.fontSizeMin = 54f;
            gameName.fontSizeMax = 96f;
            gameName.characterSpacing = 2f;
            gameName.enableWordWrapping = false;
            SetTextColor(gameName, new Color(0.96f, 1f, 1f, 1f));
            ResetTextBox(gameName);
            SetRect(gameName.rectTransform, new Vector2(0f, 372f), new Vector2(1180f, 120f));

            Shadow titleShadow = gameName.GetComponent<Shadow>();
            if (titleShadow == null)
            {
                titleShadow = gameName.gameObject.AddComponent<Shadow>();
            }
            titleShadow.effectColor = new Color(0.03f, 0.27f, 0.42f, 0.75f);
            titleShadow.effectDistance = new Vector2(0f, -8f);
        }

        Button[] buttons = mainScreen.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            string text = label != null ? label.text.Trim().ToUpperInvariant() : button.name.ToUpperInvariant();

            if (button.name == "Quit")
            {
                StyleMenuButton(button, label, text, new Vector2(430f, 112f), new Color(0.16f, 0.78f, 0.88f, 0.88f));
            }
            else if (button.name == "Play")
            {
                StyleMenuButton(button, label, text, new Vector2(520f, 126f), new Color(0.24f, 0.88f, 0.94f, 0.92f));
            }
            else
            {
                StyleMenuButton(button, label, text, new Vector2(470f, 112f), new Color(0.18f, 0.80f, 0.90f, 0.90f));
            }
        }
    }

    private static void DisableMenuSnowfall()
    {
        ParticleSystem[] particles = FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
        foreach (ParticleSystem particle in particles)
        {
            particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystemRenderer renderer = particle.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }

        GameObject cameraSnowfall = GameObject.Find("Camera Snowfall");
        if (cameraSnowfall == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(cameraSnowfall);
        }
        else
        {
            DestroyImmediate(cameraSnowfall);
        }
    }

    private static void StyleMenuButton(Button button, TMP_Text label, string text, Vector2 size, Color color)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.sizeDelta = size;

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            image.color = color;
            image.type = Image.Type.Sliced;
        }

        Shadow shadow = button.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = button.gameObject.AddComponent<Shadow>();
        }
        shadow.effectColor = new Color(0.01f, 0.09f, 0.14f, 0.42f);
        shadow.effectDistance = new Vector2(0f, -6f);

        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 1f, 1f, 0.92f);
        colors.pressedColor = new Color(0.82f, 0.94f, 0.96f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        RectTransform shine = EnsureImage("ButtonShine", rect, new Color(1f, 1f, 1f, 0.22f));
        shine.SetAsFirstSibling();
        shine.anchorMin = new Vector2(0.08f, 0.58f);
        shine.anchorMax = new Vector2(0.92f, 0.92f);
        shine.offsetMin = Vector2.zero;
        shine.offsetMax = Vector2.zero;

        RectTransform bottomShade = EnsureImage("ButtonBottomShade", rect, new Color(0f, 0.34f, 0.42f, 0.16f));
        bottomShade.SetAsFirstSibling();
        bottomShade.anchorMin = new Vector2(0.06f, 0.05f);
        bottomShade.anchorMax = new Vector2(0.94f, 0.28f);
        bottomShade.offsetMin = Vector2.zero;
        bottomShade.offsetMax = Vector2.zero;

        if (label != null)
        {
            label.text = text;
            label.fontStyle = FontStyles.Normal;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 34f;
            label.fontSizeMax = button.name == "Play" ? 68f : 58f;
            label.characterSpacing = 1.5f;
            label.enableWordWrapping = false;
            SetTextColor(label, new Color(0.98f, 1f, 1f, 1f));
            ResetTextBox(label);
            Stretch(label.rectTransform);

            Shadow textShadow = label.GetComponent<Shadow>();
            if (textShadow == null)
            {
                textShadow = label.gameObject.AddComponent<Shadow>();
            }
            textShadow.effectColor = new Color(0.01f, 0.12f, 0.18f, 0.65f);
            textShadow.effectDistance = new Vector2(0f, -4f);
        }
    }

    private static RectTransform EnsureImage(string name, RectTransform parent, Color color)
    {
        Transform existing = parent.Find(name);
        GameObject target = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        target.transform.SetParent(parent, false);

        Image image = target.GetComponent<Image>();
        image.sprite = null;
        image.color = color;
        image.raycastTarget = false;

        return target.GetComponent<RectTransform>();
    }

    private static TMP_Text FindText(Transform root, string name)
    {
        TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            if (text.name == name)
            {
                return text;
            }
        }

        return null;
    }

    private static void SetTextColor(TMP_Text text, Color color)
    {
        text.color = color;
        text.faceColor = color;
    }

    private static void ResetTextBox(TMP_Text text)
    {
        text.margin = Vector4.zero;
        text.rectTransform.localScale = Vector3.one;
        text.rectTransform.localRotation = Quaternion.identity;
        text.rectTransform.anchoredPosition3D = new Vector3(
            text.rectTransform.anchoredPosition3D.x,
            text.rectTransform.anchoredPosition3D.y,
            0f
        );
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;
    }

    private static void SetRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
