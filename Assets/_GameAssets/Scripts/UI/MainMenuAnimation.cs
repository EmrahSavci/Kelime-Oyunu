using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// WEP - Main menu animation, ported from Menu_Onizleme.html / menu.js.
/// Attach to an active menu controller. Assign UI references in the Inspector.
/// Requires LeanTween and Canvas (uGUI).
/// </summary>
[DisallowMultipleComponent]
public class MainMenuAnimation : MonoBehaviour
{
    [Header("Playback")]
    [SerializeField] private RectTransform canvasRoot;
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool ignoreTimeScale = true;

    [SerializeField] private ParticleSystem backgroundsparkleEffect;
    [Min(0.01f)] [SerializeField] private float animationSpeed = 1f;
    [Min(0.01f)] [SerializeField] private float movementMultiplier = 1f;

    [Header("Background (static)")]
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform bottomWave;

    [Header("Compass")]
    [SerializeField] private RectTransform compass;
    [SerializeField] private bool animateCompassOpacity = true;

    [Header("Clouds - same order as the HTML preview")]
    [SerializeField] private RectTransform cloudTopLeft;
    [SerializeField] private RectTransform cloudTopRight;
    [SerializeField] private RectTransform cloudMiddleLeft;
    [SerializeField] private RectTransform cloudMiddleRight;
    [SerializeField] private RectTransform cloudBottomLeft;
    [SerializeField] private RectTransform cloudBottomRight;
    [SerializeField] private RectTransform cloudBottomCenter;
    [SerializeField] private bool animateClouds = true;

    [Header("Top UI")]
    [SerializeField] private UnityEngine.UI.Button settingsButton;
    [SerializeField] private RectTransform settingsVisual;
    [SerializeField] private UnityEngine.UI.Button coinButton;
    [SerializeField] private UnityEngine.UI.Button addCoinButton;
    [SerializeField] private RectTransform coinPanel;
    [SerializeField] private RectTransform coinIcon;
    [SerializeField] private RectTransform coinAmount;
    [SerializeField] private RectTransform addCoinIcon;

    [Header("Daily Reward")]
    [SerializeField] private UnityEngine.UI.Button dailyRewardButton;
    [SerializeField] private RectTransform dailyRewardRoot;
    [SerializeField] private RectTransform giftIcon;
    [SerializeField] private RectTransform dailyRewardLabel;
    [SerializeField] private RectTransform giftSparkle;
    [SerializeField] private bool animateGift = true;

    [Header("WEP Logo")]
    [SerializeField] private RectTransform letterW;
    [SerializeField] private RectTransform letterE;
    [SerializeField] private RectTransform letterP;
    [SerializeField] private RectTransform subtitle;
    [SerializeField] private RectTransform letterWSparkle;
    [SerializeField] private RectTransform letterESparkle;
    [SerializeField] private RectTransform letterPSparkle;
    [SerializeField] private bool animateLogo = true;

    [Header("Play")]
    [SerializeField] private UnityEngine.UI.Button playButton;
    [SerializeField] private RectTransform playVisual;
    [SerializeField] private RectTransform playIcon;
    [SerializeField] private RectTransform playLabel;
    [SerializeField] private RectTransform playGlow;
    [Tooltip("Place a moving diagonal gradient Image under a rounded Mask on the Play button.")]
    [SerializeField] private RectTransform playShine;
    [SerializeField] private RectTransform playSparkleTopLeft;
    [SerializeField] private RectTransform playSparkleBottomRight;
    [SerializeField] private bool animatePlay = true;

    [Header("Bottom navigation")]
    [SerializeField] private RectTransform bottomMenu;
    [SerializeField] private UnityEngine.UI.Button shopButton;
    [SerializeField] private RectTransform shopVisual;
    [SerializeField] private UnityEngine.UI.Button collectionButton;
    [SerializeField] private RectTransform collectionVisual;
    [SerializeField] private RectTransform bottomDivider;

    [Header("Optional ambient effects - runtime instances")]
    [Tooltip("A full-stretch RectTransform behind the main UI; no Layout Group.")]
    [SerializeField] private RectTransform backgroundFxLayer;
    [Tooltip("A full-stretch RectTransform around the Play button; no Layout Group.")]
    [SerializeField] private RectTransform playFxLayer;
    [Tooltip("Transparent white/gold star Image prefab. Optional.")]
    [SerializeField] private UnityEngine.UI.Image sparklePrefab;
    [Tooltip("Transparent white soft-dot Image prefab. Optional.")]
    [SerializeField] private UnityEngine.UI.Image dotPrefab;
    [Tooltip("Optional gold dot prefab for Play particles; falls back to Dot Prefab.")]
    [SerializeField] private UnityEngine.UI.Image playDotPrefab;
    [SerializeField] private bool animateBackgroundFx = true;
    [SerializeField] private bool animatePlayFx = true;

    private const float LoopSeconds = 12f;
    private const float ClockSeconds = 48f; // 4 x 12 s; compass completes a seamless full turn.
    private const float Tau = 2f * Mathf.PI;
    private const float DesignWidth = 1080f;
    private const float DesignHeight = 2340f;

    private enum Hit { Settings, Coins, Gift, Play, Shop, Collection }

    private sealed class Pose
    {
        public RectTransform rect;
        public Vector2 pos;
        public Vector3 scale;
        public Quaternion rotation;
        public CanvasGroup group;
        public UnityEngine.UI.Graphic graphic;
        public float alpha;
    }

    private sealed class Binding
    {
        public EventTrigger trigger;
        public EventTrigger.Entry entry;
    }

    private sealed class Fx
    {
        public float a, b, d, e, h;
        public UnityEngine.UI.Image dot, star;
        public float dotAlpha, starAlpha;
    }

    private readonly Dictionary<RectTransform, Pose> poses = new Dictionary<RectTransform, Pose>();
    private readonly Dictionary<Hit, HashSet<int>> pressed = new Dictionary<Hit, HashSet<int>>();
    private readonly List<Binding> bindings = new List<Binding>();
    private readonly List<EventTrigger> ownedTriggers = new List<EventTrigger>();
    private readonly List<UnityEngine.UI.Image> spawnedFx = new List<UnityEngine.UI.Image>();
    private readonly List<Fx> glints = new List<Fx>();
    private readonly List<Fx> motes = new List<Fx>();
    private int clockId = -1;
    private bool hasStarted;
    private uint randomState;
    private float units = 1f;

    private void Start()
    {
        hasStarted = true;
        if (playOnEnable) PlayAnimations();
    }

    private void OnEnable()
    {
        if (hasStarted && playOnEnable) PlayAnimations();
    }

    private void OnDisable() { StopAnimations(); }

    private void OnDestroy()
    {
        // Only remove EventTriggers added by this controller.
        foreach (EventTrigger trigger in ownedTriggers)
            if (trigger != null && trigger.triggers.Count == 0)
                Destroy(trigger);
        ownedTriggers.Clear();
    }

    public void PlayAnimations()
    {
        if (!isActiveAndEnabled) return;
        StopAnimations();
        backgroundsparkleEffect.Play();
        Canvas.ForceUpdateCanvases();
        RectTransform root = canvasRoot;
        if (root == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null) root = canvas.rootCanvas.transform as RectTransform;
        }
        units = root != null && root.rect.width > 0f ? root.rect.width / DesignWidth : 1f;

        Cache(compass, cloudTopLeft, cloudTopRight, cloudMiddleLeft, cloudMiddleRight,
            cloudBottomLeft, cloudBottomRight, cloudBottomCenter,
            Visual(settingsVisual, settingsButton), CoinVisual(), GiftVisual(), giftIcon, giftSparkle,
            letterW, letterE, letterP, letterWSparkle, letterESparkle, letterPSparkle,
            Visual(playVisual, playButton), playShine, playSparkleTopLeft, playSparkleBottomRight,
            bottomMenu, Visual(shopVisual, shopButton), Visual(collectionVisual, collectionButton));

        Bind(settingsButton, Hit.Settings);
        Bind(coinButton, Hit.Coins);
        if (addCoinButton != coinButton) Bind(addCoinButton, Hit.Coins);
        Bind(dailyRewardButton, Hit.Gift);
        Bind(playButton, Hit.Play);
        Bind(shopButton, Hit.Shop);
        Bind(collectionButton, Hit.Collection);

        CreateAmbientEffects();
        RenderFrame(0f);

        // A single, linear LeanTween timeline synchronizes all the HTML motion.
        // No Update() method, Animator Controller or individual tween loops required.
        LTDescr clock = LeanTween.value(gameObject, 0f, ClockSeconds,
                ClockSeconds / Mathf.Max(0.01f, animationSpeed))
            .setEase(LeanTweenType.linear)
            .setIgnoreTimeScale(ignoreTimeScale)
            .setLoopClamp()
            .setOnUpdate((float t) => RenderFrame(t));
        clockId = clock.id;
    }

    public void StopAnimations()
    {
        if (clockId >= 0)
        {
            LeanTween.cancel(clockId);
            clockId = -1;
        }
        backgroundsparkleEffect.Stop();
        foreach (Binding binding in bindings)
            if (binding.trigger != null)
                binding.trigger.triggers.Remove(binding.entry);
        bindings.Clear();
        pressed.Clear();

        foreach (Pose p in poses.Values)
        {
            if (p.rect == null) continue;
            p.rect.anchoredPosition = p.pos;
            p.rect.localScale = p.scale;
            p.rect.localRotation = p.rotation;
            SetAlpha(p, p.alpha);
        }
        poses.Clear();

        foreach (UnityEngine.UI.Image image in spawnedFx)
        {
            if (image == null) continue;
            image.gameObject.SetActive(false);
            Destroy(image.gameObject);
        }
        spawnedFx.Clear();
        glints.Clear();
        motes.Clear();
    }

    public void RestartAnimations() { PlayAnimations(); }

    private static RectTransform Visual(RectTransform visual, UnityEngine.UI.Button button)
    {
        return visual != null ? visual : button != null ? button.transform as RectTransform : null;
    }

    private RectTransform CoinVisual()
    {
        return Visual(coinPanel, coinButton != null ? coinButton : addCoinButton);
    }

    private RectTransform GiftVisual() { return Visual(dailyRewardRoot, dailyRewardButton); }

    private void Cache(params RectTransform[] items)
    {
        foreach (RectTransform rect in items)
        {
            if (rect == null || poses.ContainsKey(rect)) continue;
            var p = new Pose
            {
                rect = rect, pos = rect.anchoredPosition, scale = rect.localScale,
                rotation = rect.localRotation, group = rect.GetComponent<CanvasGroup>(),
                graphic = rect.GetComponent<UnityEngine.UI.Graphic>()
            };
            p.alpha = p.group != null ? p.group.alpha : p.graphic != null ? p.graphic.color.a : 1f;
            poses.Add(rect, p);
        }
    }

    private Pose GetPose(RectTransform rect)
    {
        Pose p;
        return rect != null && poses.TryGetValue(rect, out p) ? p : null;
    }

    private void Move(RectTransform rect, float x, float y)
    {
        Pose p = GetPose(rect);
        if (p != null) p.rect.anchoredPosition = p.pos + new Vector2(x, y) * units * movementMultiplier;
    }

    private void Scale(RectTransform rect, float factor)
    {
        Pose p = GetPose(rect);
        if (p != null) p.rect.localScale = new Vector3(p.scale.x * factor, p.scale.y * factor, p.scale.z);
    }

    private void Rotate(RectTransform rect, float degrees)
    {
        Pose p = GetPose(rect);
        if (p != null) p.rect.localRotation = p.rotation * Quaternion.Euler(0f, 0f, degrees);
    }

    private static void SetAlpha(Pose p, float alpha)
    {
        if (p.group != null) p.group.alpha = Mathf.Clamp01(alpha);
        else if (p.graphic != null)
        {
            Color c = p.graphic.color;
            c.a = Mathf.Clamp01(alpha);
            p.graphic.color = c;
        }
    }

    private void Alpha(RectTransform rect, float factor)
    {
        Pose p = GetPose(rect);
        if (p != null) SetAlpha(p, p.alpha * factor);
    }

    private static float Bell(float value, float center, float width)
    {
        float q = (value - center) / width;
        return Mathf.Exp(-q * q);
    }

    private bool IsPressed(Hit hit)
    {
        return pressed.TryGetValue(hit, out HashSet<int> pointers) && pointers.Count > 0;
    }

    private void Bind(UnityEngine.UI.Button button, Hit hit)
    {
        if (button == null) return;
        EventTrigger trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
            ownedTriggers.Add(trigger);
        }

        AddEntry(trigger, EventTriggerType.PointerDown, data =>
        {
            var pointer = data as PointerEventData;
            if (pointer == null || pointer.button != PointerEventData.InputButton.Left ||
                !button.IsActive() || !button.IsInteractable()) return;
            if (!pressed.TryGetValue(hit, out HashSet<int> pointers))
            {
                pointers = new HashSet<int>();
                pressed.Add(hit, pointers);
            }
            pointers.Add(pointer.pointerId);
        });

        System.Action<BaseEventData> release = data =>
        {
            var pointer = data as PointerEventData;
            if (!pressed.TryGetValue(hit, out HashSet<int> pointers)) return;
            if (pointer != null) pointers.Remove(pointer.pointerId);
            else pointers.Clear();
        };
        AddEntry(trigger, EventTriggerType.PointerUp, release);
        AddEntry(trigger, EventTriggerType.PointerExit, release);
        AddEntry(trigger, EventTriggerType.Cancel, release);
    }

    private void AddEntry(EventTrigger trigger, EventTriggerType type, System.Action<BaseEventData> action)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(data => action(data));
        trigger.triggers.Add(entry);
        bindings.Add(new Binding { trigger = trigger, entry = entry });
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) pressed.Clear();
    }

    private void RenderFrame(float time)
    {
        float t = Mathf.Repeat(time, LoopSeconds);
        float phase = t * Tau / LoopSeconds;

        if (animateClouds)
        {
            Drift(cloudTopLeft, phase, -1.1f);
            Drift(cloudTopRight, phase, 1.64f);
            Drift(cloudMiddleLeft, phase, 2.15f);
            Drift(cloudMiddleRight, phase, -2.2f);
            Drift(cloudBottomLeft, phase, .67f);
            Drift(cloudBottomRight, phase, 3.11f);
            Drift(cloudBottomCenter, phase, 1.21f);
        }

        // 90 degrees per 12 seconds, without a jump even for asymmetric sprites.
        Rotate(compass, -360f * Mathf.Repeat(time, ClockSeconds) / ClockSeconds);
        if (animateCompassOpacity)
            Alpha(compass, (.253f + .019f * Mathf.Sin(phase * 2f)) / .500f);

        Scale(Visual(settingsVisual, settingsButton), IsPressed(Hit.Settings) ? .94f : 1f);
        Scale(CoinVisual(), IsPressed(Hit.Coins) ? .96f : 1f);

        // The label follows the reward root; just the gift icon swings and hops.
        Scale(GiftVisual(), IsPressed(Hit.Gift) ? 1.04f / 1.15f : 1f);
        if (animateGift)
        {
            float n = Mathf.Repeat(t, 6f) - 3.24f;
            float swing = Mathf.Sin(n * 24f) * Bell(n, 0f, .36f) * .136f;
            float hop = Mathf.Abs(n) < .27f
                ? Mathf.Max(0f, Mathf.Sin((n + .27f) * Mathf.PI / .54f)) : 0f;
            Rotate(giftIcon, -swing * Mathf.Rad2Deg);
            Move(giftIcon, 0f, 10f * hop);
            Flash(giftSparkle, Bell(n, .4f, .19f));
        }
        else Flash(giftSparkle, 0f);

        if (animateLogo)
        {
            float local = Mathf.Repeat(t, 6f);
            Tile(letterW, letterWSparkle, local, 0f, 37f, 1f);
            Tile(letterE, letterESparkle, local, .205f, 27f, 0f);
            Tile(letterP, letterPSparkle, local, .41f, 37f, -1f);
        }
        else
        {
            Flash(letterWSparkle, 0f);
            Flash(letterESparkle, 0f);
            Flash(letterPSparkle, 0f);
        }

        float playT = Mathf.Repeat(t + .22f, 4f);
        float pulse = animatePlay ? 1f + .011f * Mathf.Sin(phase * 3f) : 1f;
        Scale(Visual(playVisual, playButton), pulse * (IsPressed(Hit.Play) ? .948f : 1f));

        if (animatePlay)
        {
            bool showShine = playT > .32f && playT < 1.65f;
            // Center the shine RectTransform under the button's mask in the Inspector.
            Move(playShine, -575f + (playT - .32f) * 850f, 0f);
            Alpha(playShine, showShine ? .236f : 0f);
            Flash(playSparkleTopLeft, Bell(playT, .62f, .18f));
            Flash(playSparkleBottomRight, Bell(playT, 1.36f, .17f));
        }
        else
        {
            Alpha(playShine, 0f);
            Flash(playSparkleTopLeft, 0f);
            Flash(playSparkleBottomRight, 0f);
        }

        if (bottomMenu != null)
            Scale(bottomMenu, IsPressed(Hit.Shop) || IsPressed(Hit.Collection) ? .977f : 1f);
        else
        {
            Scale(Visual(shopVisual, shopButton), IsPressed(Hit.Shop) ? .977f : 1f);
            Scale(Visual(collectionVisual, collectionButton), IsPressed(Hit.Collection) ? .977f : 1f);
        }

        AnimateAmbient(t, phase);
    }

    private void Drift(RectTransform rect, float phase, float offset)
    {
        Move(rect, 46f * Mathf.Sin(phase + offset), -9f * Mathf.Sin(phase * 2f + offset));
    }

    private void Tile(RectTransform rect, RectTransform sparkle, float local,
        float offset, float bounceHeight, float direction)
    {
        float q = local - .45f - offset;
        float up = q >= 0f && q < .55f
            ? Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * q / .55f)), 1.6f) : 0f;
        float down = 4f * Bell(q, -.058f, .055f) + 4.5f * Bell(q, .607f, .066f);
        Move(rect, 0f, bounceHeight * up - down);
        Scale(rect, 1f + .016f * up);
        Rotate(rect, direction * up * .033f * Mathf.Rad2Deg);

        // Sparkle is expected to be a sibling, not a child of the bouncing tile.
        // If it is a child, the parent already contributes the bounce.
        if (sparkle != null)
            Move(sparkle, 0f, rect != null && sparkle.IsChildOf(rect) ? 0f : 36f * up);
        Flash(sparkle, Bell(q, .25f, .12f));
    }

    private void Flash(RectTransform rect, float strength)
    {
        if (rect == null) return;
        strength = Mathf.Clamp01(strength);
        Scale(rect, strength);
        Alpha(rect, strength > .02f ? 1f : 0f);
    }

    // Optional sprite effects are generated once per playback, never every frame.
    private float Random01()
    {
        unchecked { randomState = randomState * 1664525u + 1013904223u; }
        return (float)(randomState / 4294967296.0);
    }

    private Fx RandomFx()
    {
        return new Fx { a = Random01(), b = Random01(), d = Random01(), e = Random01(), h = Random01() };
    }

    private UnityEngine.UI.Image Spawn(UnityEngine.UI.Image prefab, RectTransform layer, string fxName)
    {
        if (prefab == null || layer == null) return null;
        var image = Instantiate(prefab, layer, false);
        image.name = fxName;
        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
        rect.anchoredPosition = Vector2.zero;
        foreach (UnityEngine.UI.Graphic graphic in image.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
            graphic.raycastTarget = false;
        image.gameObject.SetActive(true);
        spawnedFx.Add(image);
        return image;
    }

    private void CreateAmbientEffects()
    {
        randomState = 123234u;
        for (int i = 0; i < 34; i++)
        {
            Fx fx = RandomFx();
            if (!animateBackgroundFx || backgroundFxLayer == null) continue;
            fx.dot = Spawn(dotPrefab, backgroundFxLayer, "SkyDot_" + i);
            if (fx.h > .79f) fx.star = Spawn(sparklePrefab, backgroundFxLayer, "SkyStar_" + i);
            fx.dotAlpha = fx.dot != null ? fx.dot.color.a : 1f;
            fx.starAlpha = fx.star != null ? fx.star.color.a : 1f;
            glints.Add(fx);
        }
        for (int i = 0; i < 27; i++)
        {
            Fx fx = RandomFx();
            if (!animatePlayFx || playFxLayer == null) continue;
            if (fx.h > .59f)
                fx.star = Spawn(sparklePrefab, playFxLayer, "PlayStar_" + i);
            else
                fx.dot = Spawn(playDotPrefab != null ? playDotPrefab : dotPrefab, playFxLayer, "PlayDot_" + i);
            fx.dotAlpha = fx.dot != null ? fx.dot.color.a : 1f;
            fx.starAlpha = fx.star != null ? fx.star.color.a : 1f;
            motes.Add(fx);
        }
    }

    private static void DrawFx(UnityEngine.UI.Image image, RectTransform layer,
        float x, float y, float radius, float opacity)
    {
        if (image == null || layer == null) return;
        Vector2 size = layer.rect.size;
        RectTransform rect = image.rectTransform;
        rect.anchoredPosition = new Vector2((x / DesignWidth - .5f) * size.x,
                                           (.5f - y / DesignHeight) * size.y);
        rect.sizeDelta = Vector2.one * (2f * Mathf.Max(0f, radius) * size.x / DesignWidth);
        Color color = image.color;
        color.a = Mathf.Clamp01(opacity);
        image.color = color;
    }

    private void AnimateAmbient(float t, float phase)
    {
        foreach (Fx fx in glints)
        {
            float j = phase + Tau * fx.d;
            float x = fx.a * 1050f + 15f + 14f * Mathf.Sin(j);
            float y = 295f + 1117f * fx.b + 20f * Mathf.Cos(j);
            float glow = .5f + .5f * Mathf.Sin(j * 3f);
            float visible = x > 780f && y < 570f ? 0f : 1f;
            DrawFx(fx.dot, backgroundFxLayer, x, y, 1.8f + fx.e * 2.8f,
                visible * fx.dotAlpha * (.15f + glow * .48f));
            DrawFx(fx.star, backgroundFxLayer, x, y, 6f + glow * 15f,
                visible * fx.starAlpha * glow * .64f);
        }
        foreach (Fx fx in motes)
        {
            float q = Mathf.Repeat(t / 4f + fx.d, 1f);
            float amount = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(q * Mathf.PI)), 1.32f);
            float edge = fx.a > .5f ? 1f : -1f;
            float x = 540f + edge * (321f + 140f * fx.b + 23f * Mathf.Cos(Tau * q + fx.h * 6f));
            float y = 1780f - 450f * q + fx.e * 40f;
            float r = amount * (7f + 16f * fx.e);
            float visible = Mathf.Abs(x - 540f) < 352f && y > 1490f && y < 1725f ? 0f : 1f;
            DrawFx(fx.star, playFxLayer, x, y, r, visible * fx.starAlpha * amount);
            DrawFx(fx.dot, playFxLayer, x, y, r * .88f, visible * fx.dotAlpha * amount);
        }
    }
}
