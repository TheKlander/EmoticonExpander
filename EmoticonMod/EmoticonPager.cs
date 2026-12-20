using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

// Paging state + helpers
public static class EmoticonPager
{
    public static ConfigEntry<int> PageSize;
    public static ConfigEntry<int> OffsetX;
    public static ConfigEntry<int> OffsetY;
    public static ConfigEntry<bool> DragScroll;

    public static int Page;              // zero-based
    public static int BuiltPageSize = 28; // page size used for the page currently on screen
    public static bool EmoticonMode;     // true while the menu shows emoticons (not actions)
    public static UiActionsMenu Menu;

    public static void Init(ConfigFile config)
    {
        DragScroll = config.Bind("Pager", "DragScroll", true, "true = all emotes in one strip you drag sideways (no arrows). false = Prev/Next arrows.");
        PageSize = config.Bind("Pager", "IconsPerPage", 28, "How many emoticons to show per page.");
        OffsetX = config.Bind("Pager", "ButtonOffsetX", 0, "Move the Prev/Next buttons horizontally (pixels).");
        OffsetY = config.Bind("Pager", "ButtonOffsetY", 50, "Move the Prev/Next buttons vertically (pixels).");
    }

    public static int PageCount
    {
        get
        {
            var d = EmoticonActionData._EmoticonActionData;
            if (d == null || d.Emoticons == null || DragScroll.Value) return 1;
            int size = Mathf.Max(1, PageSize.Value);
            return Mathf.Max(1, Mathf.CeilToInt(d.Emoticons.Length / (float)size));
        }
    }

    public static void ChangePage(int delta)
    {
        if (Menu == null || !EmoticonMode) return;
        int newPage = Mathf.Clamp(Page + delta, 0, PageCount - 1);
        if (newPage == Page) return;
        Page = newPage;
        Menu.AddEmoticons(); // rebuilt by the prefix below, using the new Page
    }
}

// Simple on-screen Prev / Next buttons + PageUp/PageDown keys
public class EmoticonPagerGUI : MonoBehaviour
{
    private void Update()
    {
        if (!Visible()) return;
        if (Input.GetKeyDown(KeyCode.PageDown)) EmoticonPager.ChangePage(1);
        if (Input.GetKeyDown(KeyCode.PageUp)) EmoticonPager.ChangePage(-1);
    }

    private static bool Visible()
    {
        return !EmoticonPager.DragScroll.Value
            && EmoticonPager.EmoticonMode
            && EmoticonPager.Menu != null
            && EmoticonPager.Menu.GetVisibility();
    }

    private void OnGUI()
    {
        if (!Visible()) return;

        float x = Screen.width * 0.5f;
        float y = Screen.height * 0.5f;

        // Try to sit under the menu itself
        Camera cam = UICamera.mainCamera;
        if (cam != null)
        {
            Vector3 p = cam.WorldToScreenPoint(EmoticonPager.Menu.transform.position);
            x = p.x;
            y = Screen.height - p.y;
        }
        x += EmoticonPager.OffsetX.Value;
        y += EmoticonPager.OffsetY.Value;

        GUI.depth = -1000;
        if (GUI.Button(new Rect(x, y, 40, 24), "<"))
            EmoticonPager.ChangePage(-1);
        GUI.Label(new Rect(x + 46, y + 2, 80, 24),
            (EmoticonPager.Page + 1) + " / " + EmoticonPager.PageCount);
        if (GUI.Button(new Rect(x + 120, y, 40, 24), ">"))
            EmoticonPager.ChangePage(1);
    }
}

// Reset to page 1 whenever the emoticon panel is opened
[HarmonyPatch(typeof(UiActions), nameof(UiActions.ShowEmoticons))]
public static class ShowEmoticonsPatch
{
    static void Prefix()
    {
        EmoticonPager.Page = 0;
    }
}

// Replace AddEmoticons so it only builds the current page
[HarmonyPatch(typeof(UiActionsMenu), nameof(UiActionsMenu.AddEmoticons))]
public static class AddEmoticonsPagedPatch
{
    static bool Prefix(UiActionsMenu __instance, KAUIMenuGrid ___mCurrentGrid, ref ActionsDisplay ___mSelected)
    {
        if (EmoticonActionData._Bundle == null)
            return false;

        // Make sure the extra emotes are in the list (doesn't depend on the XML hook firing)
        try { EmoticonActionDataPatch.Inject(); }
        catch (System.Exception e) { EmoticonExpanderPlugin.Log.LogError("Inject failed: " + e); }

        EmoticonPager.Menu = __instance;
        EmoticonPager.EmoticonMode = true;
        ___mSelected = ActionsDisplay.EMOTICONS;

        var all = EmoticonActionData._EmoticonActionData.Emoticons;
        int size = Mathf.Max(1, EmoticonPager.PageSize.Value);
        if (EmoticonPager.DragScroll.Value)
        {
            // Show everything: columns of "pages" laid out to the right, no snapping back
            size = Mathf.Max(1, all.Length);
            EmoticonPager.Page = 0;
            ___mCurrentGrid._ArrangeItemsPagewise = true;
            __instance._PageFlip = false;
            __instance._PageFlipSnapOnRelease = false;
        }
        EmoticonPager.BuiltPageSize = size;
        EmoticonPager.Page = Mathf.Clamp(EmoticonPager.Page, 0, EmoticonPager.PageCount - 1);

        EmoticonExpanderPlugin.Log.LogInfo("Emoticons in list: " + all.Length + ", pages: " + EmoticonPager.PageCount);

        int start = EmoticonPager.Page * size;
        int end = Mathf.Min(start + size, all.Length);

        __instance.ClearItems();

        for (int i = start; i < end; i++)
        {
            var emoticon = all[i];
            Texture2D tex = (Texture2D)EmoticonActionData._Bundle.LoadAsset(emoticon.Icon);
            if (tex == null)
                EmoticonExpanderPlugin.Log.LogWarning("Icon not found in bundle: '" + emoticon.Icon + "' (emote ID " + emoticon.ID + ")");

            KAWidget w = __instance.AddWidget(typeof(KAButton), tex,
                Shader.Find("Unlit/Transparent Colored"), emoticon.ID.ToString());
            w.transform.parent = ___mCurrentGrid.transform;
            w.transform.localScale = new Vector3(__instance._IconSize.x, __instance._IconSize.y, 1f);
            w.GetComponent<BoxCollider>().size = new Vector3(
                w.GetUITexture().localSize.x, w.GetUITexture().localSize.y, 1f);
            UtUtilities.SetLayerRecursively(w.gameObject, ___mCurrentGrid.gameObject.layer);

            if (emoticon.Locked && !SubscriptionInfo.pIsMember)
            {
                KAWidget lockW = __instance.AddWidget("lock");
                lockW.SetVisibility(true);
                w.AddChild(lockW);
            }
        }

        __instance.SetVisibility(true);
        return false; // skip original
    }
}

// Actions tab: turn emoticon mode off
[HarmonyPatch(typeof(UiActionsMenu), nameof(UiActionsMenu.AddActions))]
public static class AddActionsPatch
{
    static void Prefix()
    {
        EmoticonPager.EmoticonMode = false;
    }
}

// The original OnClick looks up Emoticons[GetSelectedItemIndex()].
// With paging, the index inside the menu is relative to the page, so add the page offset.
[HarmonyPatch(typeof(KAUIMenu), nameof(KAUIMenu.GetSelectedItemIndex))]
public static class SelectedIndexOffsetPatch
{
    static void Postfix(KAUIMenu __instance, ref int __result)
    {
        if (__result >= 0 && __instance is UiActionsMenu && EmoticonPager.EmoticonMode)
            __result += EmoticonPager.Page * EmoticonPager.BuiltPageSize;
    }
}