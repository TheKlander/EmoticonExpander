using BepInEx;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("com.theklander.emoticonexpander", "Emoticon Expander", "1.0.0")]
public class EmoticonExpanderPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("Emoticon Expander loaded");

        Harmony harmony = new Harmony("com.theklander.emoticonexpander");
        harmony.PatchAll();
    }
}
