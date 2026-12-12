using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu principal original da NOVA ERA, inspirado no formato de menus de battle royale.
public class NovaEraMainMenu : MonoBehaviour
{
    private Canvas canvas;
    private GameObject eventsPanel;
    private Text statusText;
    private Font font;

    private void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        HideOldCanvases();
        BuildMenu();
    }

    private void HideOldCanvases()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        for (int i = 0; i < canvases.Length; i++) canvases[i].gameObject.SetActive(false);
    }

    private void BuildMenu()
    {
        GameObject root = new GameObject("NOVA ERA - Main Menu");
        canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        root.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        root.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        root.AddComponent<GraphicRaycaster>();

        AddPanel(root.transform, new Color(0.025f, 0.04f, 0.08f, 0.96f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        AddPanel(root.transform, new Color(0.05f, 0.22f, 0.34f, 0.95f), new Vector2(0, 0), new Vector2(0.34f, 1), Vector2.zero, Vector2.zero);
        AddText(root.transform, "NOVA ERA", 64, new Color(0.2f, 0.9f, 1f), new Vector2(0, 0.77f), new Vector2(0, 0.95f), TextAnchor.MiddleCenter);
        AddText(root.transform, "ZONA DE COMBATE", 20, Color.white, new Vector2(0, 0.72f), new Vector2(0, 0.79f), TextAnchor.MiddleCenter);

        AddButton(root.transform, "JOGAR AGORA", new Vector2(0.06f, 0.55f), new Vector2(0.28f, 0.64f), StartGame, new Color(0.95f, 0.55f, 0.12f));
        AddButton(root.transform, "EVENTOS", new Vector2(0.06f, 0.43f), new Vector2(0.28f, 0.51f), ShowEvents, new Color(0.08f, 0.55f, 0.7f));
        AddButton(root.transform, "INVENTÁRIO", new Vector2(0.06f, 0.31f), new Vector2(0.28f, 0.39f), ShowInventory, new Color(0.08f, 0.55f, 0.7f));
        AddButton(root.transform, "CONFIGURAÇÕES", new Vector2(0.06f, 0.19f), new Vector2(0.28f, 0.27f), ShowSettings, new Color(0.08f, 0.55f, 0.7f));
        AddButton(root.transform, "SAIR", new Vector2(0.06f, 0.07f), new Vector2(0.28f, 0.15f), Quit, new Color(0.35f, 0.12f, 0.18f));

        AddText(root.transform, "TEMPORADA 01  |  OPERAÇÃO HORIZONTE", 24, Color.white, new Vector2(0.42f, 0.79f), new Vector2(0.94f, 0.85f), TextAnchor.MiddleLeft);
        AddText(root.transform, "Escolha seu próximo salto", 42, new Color(0.85f, 0.95f, 1f), new Vector2(0.42f, 0.70f), new Vector2(0.94f, 0.78f), TextAnchor.MiddleLeft);
        statusText = AddText(root.transform, "EVENTO EM DESTAQUE\n\nQueda Relâmpago\nGanhe recompensas ao sobreviver dentro da zona segura.", 28, Color.white, new Vector2(0.42f, 0.38f), new Vector2(0.90f, 0.64f), TextAnchor.UpperLeft);

        eventsPanel = AddPanel(root.transform, new Color(0.02f, 0.08f, 0.14f, 0.98f), new Vector2(0.39f, 0.22f), new Vector2(0.94f, 0.68f), Vector2.zero, Vector2.zero);
        eventsPanel.SetActive(false);
        AddText(eventsPanel.transform, "EVENTOS DA TEMPORADA", 34, new Color(0.25f, 0.9f, 1f), new Vector2(0.05f, 0.75f), new Vector2(0.95f, 0.95f), TextAnchor.MiddleCenter);
        AddText(eventsPanel.transform, "QUEDA RELÂMPAGO\nSobreviva 5 minutos — recompensa: 500 créditos\n\nCAÇADA URBANA\nElimine 10 inimigos — recompensa: skin de arma\n\nDESAFIO DA ZONA\nFique dentro da zona segura — recompensa: emblema", 24, Color.white, new Vector2(0.10f, 0.18f), new Vector2(0.90f, 0.73f), TextAnchor.UpperLeft);
        AddButton(eventsPanel.transform, "FECHAR", new Vector2(0.38f, 0.03f), new Vector2(0.62f, 0.14f), HideEvents, new Color(0.9f, 0.45f, 0.1f));
    }

    private GameObject AddPanel(Transform parent, Color color, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject("Panel");
        obj.transform.SetParent(parent, false);
        Image image = obj.AddComponent<Image>(); image.color = color;
        RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = pos; rect.offsetMax = size;
        return obj;
    }

    private Text AddText(Transform parent, string value, int size, Color color, Vector2 min, Vector2 max, TextAnchor anchor)
    {
        GameObject obj = new GameObject("Text"); obj.transform.SetParent(parent, false);
        Text text = obj.AddComponent<Text>(); text.text = value; text.font = font; text.fontSize = size; text.color = color; text.alignment = anchor; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
        RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        return text;
    }

    private void AddButton(Transform parent, string label, Vector2 min, Vector2 max, UnityEngine.Events.UnityAction action, Color color)
    {
        GameObject obj = new GameObject(label); obj.transform.SetParent(parent, false);
        Image image = obj.AddComponent<Image>(); image.color = color;
        Button button = obj.AddComponent<Button>(); button.onClick.AddListener(action);
        ColorBlock colors = button.colors; colors.highlightedColor = Color.white; colors.pressedColor = new Color(1f, 0.75f, 0.3f); button.colors = colors;
        RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Text text = AddText(obj.transform, label, 22, Color.white, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter); text.fontStyle = FontStyle.Bold;
    }

    private void StartGame() { SceneManager.LoadScene(1); }
    private void ShowEvents() { eventsPanel.SetActive(true); }
    private void HideEvents() { eventsPanel.SetActive(false); }
    private void ShowInventory() { statusText.text = "INVENTÁRIO\n\nRIFLE MK-I       EQUIPADO\nSMG VORTEX       DISPONÍVEL\nSHOTGUN 12       DISPONÍVEL\n\nColete itens durante a partida para melhorar seu equipamento."; }
    private void ShowSettings() { statusText.text = "CONFIGURAÇÕES\n\nQualidade: ALTA\nIdioma: PORTUGUÊS\nControles: TOUCH\n\nUse as opções do Unity para ajustar resolução e áudio."; }
    private void Quit() { Application.Quit(); }
}
