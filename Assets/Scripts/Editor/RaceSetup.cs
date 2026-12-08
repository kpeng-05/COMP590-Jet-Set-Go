using Oculus.Interaction;
using Oculus.Interaction.Surfaces;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// One-time scene setup for the race. Run from the menu, then save the scene.
public static class RaceSetup
{
    [MenuItem("Tools/Jet Set Go/Set Up Race Objects")]
    public static void SetUp()
    {
        JetControllers controls = Object.FindAnyObjectByType<JetControllers>();
        OVRCameraRig rig = controls ? controls.GetComponentInChildren<OVRCameraRig>() : null;
        if (!rig)
        {
            Debug.LogError("Open JetSetGo.unity first: no Jet with a camera rig was found.");
            return;
        }

        GameObject jet = controls.gameObject;
        if (jet.GetComponent<JetRace>())
        {
            Debug.LogWarning("Race objects are already set up.");
            return;
        }

        JetRace race = Undo.AddComponent<JetRace>(jet);

        OVRScreenFade fade = Undo.AddComponent<OVRScreenFade>(
            rig.transform.Find("TrackingSpace/CenterEyeAnchor").gameObject);
        fade.fadeOnStart = false;

        // The walls reach y = 50. Both kill boxes cover the whole L-shaped course.
        Zone("HeightLimit", RaceZone.Type.Kill, new Vector3(500, 50.5f, 50), new Vector3(1200, 1, 1200));
        // Backstop for the gap in the ground at the corner.
        Zone("FloorBackstop", RaceZone.Type.Kill, new Vector3(500, -1.5f, 50), new Vector3(1200, 1, 1200));
        Zone("Checkpoint 1", RaceZone.Type.Checkpoint, new Vector3(1, 25, 480), new Vector3(90, 50, 1));
        Zone("FinishLine", RaceZone.Type.Finish, new Vector3(850, 25, 549.4f), new Vector3(1, 50, 90));

        SpeedGaugeObject(jet);
        Set(race, "screenFade", fade);
        Set(race, "winPanel", WinPanel(jet.transform, race));

        if (!Object.FindAnyObjectByType<EventSystem>())
        {
            Undo.RegisterCreatedObjectUndo(
                new GameObject("EventSystem", typeof(EventSystem), typeof(PointableCanvasModule)), "Race setup");
        }

        EditorSceneManager.MarkSceneDirty(jet.scene);
        Debug.Log("Race objects created. Check their positions, then save the scene.");
    }

    // Safe to run again, e.g. after adding a missing clip.
    [MenuItem("Tools/Jet Set Go/Hook Up Sounds")]
    public static void HookUpSounds()
    {
        Debug.Assert(JetAudio.Third(1, 75) == 0 && JetAudio.Third(26, 75) == 1 && JetAudio.Third(75, 75) == 2);

        JetRace race = Object.FindAnyObjectByType<JetRace>();
        if (!race)
        {
            Debug.LogError("Open JetSetGo.unity and run Set Up Race Objects first.");
            return;
        }

        JetAudio sounds = race.GetComponent<JetAudio>();
        if (!sounds) sounds = Undo.AddComponent<JetAudio>(race.gameObject);

        foreach (string name in new[] { "engineBase", "engine25", "engine50", "crash1", "crash2", "finish" })
        {
            string[] found = AssetDatabase.FindAssets($"{name} t:AudioClip", new[] { "Assets/Sound" });
            if (found.Length == 0) Debug.LogWarning($"No audio clip named {name} in Assets/Sound.");
            else Set(sounds, name, AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(found[0])));
        }

        EditorSceneManager.MarkSceneDirty(race.gameObject.scene);
        Debug.Log("Sounds hooked up. Save the scene.");
    }

    private static void Zone(string name, RaceZone.Type type, Vector3 position, Vector3 size)
    {
        var zone = new GameObject(name, typeof(BoxCollider), typeof(RaceZone));
        Undo.RegisterCreatedObjectUndo(zone, "Race setup");
        zone.transform.position = position;
        BoxCollider box = zone.GetComponent<BoxCollider>();
        box.size = size;
        box.isTrigger = true;
        zone.GetComponent<RaceZone>().type = type;
    }

    private static void SpeedGaugeObject(GameObject jet)
    {
        var root = new GameObject("SpeedGauge");
        Undo.RegisterCreatedObjectUndo(root, "Race setup");
        Place(root.transform, jet.transform, new Vector3(0, 0.45f, 0.6f));
        root.transform.localRotation = Quaternion.Euler(20, 0, 0); // tipped up toward the pilot

        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Box";
        Object.DestroyImmediate(box.GetComponent<Collider>()); // would count as part of the jet's hull
        Place(box.transform, root.transform, Vector3.zero);
        box.transform.localScale = new Vector3(0.16f, 0.09f, 0.03f);

        var renderer = box.GetComponent<MeshRenderer>();
        var gray = new Material(renderer.sharedMaterial) { color = Color.gray };
        AssetDatabase.CreateAsset(gray, AssetDatabase.GenerateUniqueAssetPath("Assets/Materials/GaugeGray.mat"));
        renderer.sharedMaterial = gray;

        Canvas canvas = WorldCanvas("Readout", root.transform, new Vector3(0, 0, -0.016f), new Vector2(160, 90));
        Text label = Label(canvas.transform, "0", 60, Vector2.zero, new Vector2(160, 90));

        SpeedGauge gauge = root.AddComponent<SpeedGauge>();
        Set(gauge, "jet", jet.GetComponent<Rigidbody>());
        Set(gauge, "label", label);
    }

    private static GameObject WinPanel(Transform jet, JetRace race)
    {
        var size = new Vector2(600, 400);
        Canvas canvas = WorldCanvas("WinPanel", jet, new Vector3(0, 0.7f, 0.9f), size);
        Undo.RegisterCreatedObjectUndo(canvas.gameObject, "Race setup");
        canvas.sortingOrder = 100;
        canvas.gameObject.AddComponent<GraphicRaycaster>();
        Box(canvas.transform, "Background", Color.gray, Vector2.zero, size);
        Label(canvas.transform, "You Win!", 72, new Vector2(0, 80), new Vector2(560, 120));

        GameObject buttonBox = Box(canvas.transform, "PlayAgain", Color.white, new Vector2(0, -80), new Vector2(320, 100));
        Button button = buttonBox.AddComponent<Button>();
        Label(buttonBox.transform, "Play Again", 48, Vector2.zero, new Vector2(320, 100)).color = Color.black;
        UnityEventTools.AddPersistentListener(button.onClick, race.Restart);

        // Meta Interaction SDK wiring so the controller ray can click the canvas.
        var pointable = canvas.gameObject.AddComponent<PointableCanvas>();
        pointable.InjectAllPointableCanvas(canvas);

        var surface = new GameObject("RaySurface");
        Place(surface.transform, canvas.transform, Vector3.zero);
        var plane = surface.AddComponent<PlaneSurface>();
        var clipper = surface.AddComponent<BoundsClipper>();
        clipper.Size = new Vector3(size.x, size.y, 1);
        var clipped = surface.AddComponent<ClippedPlaneSurface>();
        clipped.InjectAllClippedPlaneSurface(plane, new IBoundsClipper[] { clipper });
        var interactable = surface.AddComponent<RayInteractable>();
        interactable.InjectAllRayInteractable(clipped);
        interactable.InjectOptionalPointableElement(pointable);

        canvas.gameObject.SetActive(false);
        return canvas.gameObject;
    }

    private static void Place(Transform child, Transform parent, Vector3 localPosition)
    {
        child.SetParent(parent, false);
        child.localPosition = localPosition;
    }

    // 1000 canvas units = 1 metre.
    private static Canvas WorldCanvas(string name, Transform parent, Vector3 localPosition, Vector2 size)
    {
        var canvas = new GameObject(name, typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        Place(canvas.transform, parent, localPosition);
        canvas.transform.localScale = Vector3.one * 0.001f;
        ((RectTransform)canvas.transform).sizeDelta = size;
        return canvas;
    }

    private static GameObject Box(Transform parent, string name, Color color, Vector2 position, Vector2 size)
    {
        var box = new GameObject(name, typeof(RectTransform), typeof(Image));
        box.transform.SetParent(parent, false);
        box.GetComponent<Image>().color = color;
        var rect = (RectTransform)box.transform;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return box;
    }

    private static Text Label(Transform parent, string content, int fontSize, Vector2 position, Vector2 size)
    {
        var label = new GameObject("Text", typeof(RectTransform)).AddComponent<Text>();
        label.transform.SetParent(parent, false);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.text = content;
        label.fontSize = fontSize;
        label.alignment = TextAnchor.MiddleCenter;
        label.rectTransform.anchoredPosition = position;
        label.rectTransform.sizeDelta = size;
        return label;
    }

    private static void Set(Object target, string field, Object value)
    {
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }
}
