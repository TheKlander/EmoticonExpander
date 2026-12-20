using BepInEx;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("com.theklander.emoticonexpander", "Emoticon Expander", "1.1.0")]
public class EmoticonExpanderPlugin : BaseUnityPlugin
{
    public static BepInEx.Logging.ManualLogSource Log;

    private void Awake()
    {
        Log = Logger;
        Logger.LogInfo("Emoticon Expander loaded");

        EmoticonPager.Init(Config);

        var go = new GameObject("EmoticonPagerGUI");
        go.hideFlags = HideFlags.HideAndDontSave;
        DontDestroyOnLoad(go);
        go.AddComponent<EmoticonPagerGUI>();

        Harmony harmony = new Harmony("com.theklander.emoticonexpander");
        harmony.PatchAll();
    }
}
