using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BootstrapScene : MonoBehaviour
{
    private static GameObject playerCube;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BuildWorld()
    {
        // 1. سماء زرقاء خفيفة + كاميرا
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.53f, 0.81f, 0.98f);
        cam.transform.position = new Vector3(0f, 5f, -10f);
        cam.transform.LookAt(Vector3.zero);

        // 2. إضاءة بسيطة
        GameObject lightObj = new GameObject("Directional Light");
        Light light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // 3. أرض فارغة
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(3f, 1f, 3f);
        ground.GetComponent<Renderer>().material.color = new Color(0.85f, 0.85f, 0.85f);

        // 4. مكعب اللاعب
        playerCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        playerCube.name = "PlayerCube";
        playerCube.transform.position = new Vector3(0f, 0.5f, 0f);
        playerCube.GetComponent<Renderer>().material.color = new Color(0.9f, 0.25f, 0.2f);
        PlayerController controller = playerCube.AddComponent<PlayerController>();

        // 5. EventSystem للمس
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        // 6. Canvas والأزرار
        GameObject canvasObj = new GameObject("UI_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvasObj.AddComponent<GraphicRaycaster>();

        CreateButton(canvasObj.transform, "LEFT",  new Vector2(-420, -250), () => controller.Move(-1));
        CreateButton(canvasObj.transform, "RIGHT", new Vector2(-240, -250), () => controller.Move(1));
        CreateButton(canvasObj.transform, "JUMP",  new Vector2( 420, -250), () => controller.Jump());
    }

    static void CreateButton(Transform parent, string label, Vector2 anchoredPos, System.Action onClick)
    {
        GameObject btnObj = new GameObject("Btn_" + label);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(140, 80);
        rect.anchoredPosition = anchoredPos;

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.55f);

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() => onClick());

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        Text txt = txtObj.AddComponent<Text>();
        txt.text = label;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontSize = 24;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }
}
