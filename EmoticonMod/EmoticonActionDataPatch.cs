using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[HarmonyPatch(typeof(EmoticonActionData))]
[HarmonyPatch("XmlLoadEventHandler")]
public static class EmoticonActionDataPatch
{
    static void Postfix(
        string inURL,
        RsResourceLoadEvent inEvent,
        float inProgress,
        object inObject,
        object inUserData)
    {
        // Only run once the XML is fully loaded
        if (!inEvent.Equals(RsResourceLoadEvent.COMPLETE))
            return;

        var data = EmoticonActionData._EmoticonActionData;
        if (data == null || data.Emoticons == null)
            return;

        // Prevent duplicate injection if XML reloads
        if (data.Emoticons.Any(e => e.ID == 5))
            return;

        List<EmoticonActionData.Emoticon> emotes =
            data.Emoticons.ToList();

        // Add emotes with fixed IDs
        AddEmote(emotes, 5, "Devilish", "IcoEmotesDevil");
        AddEmote(emotes, 24, "GreatWink", "IcoEmotesGreatWink");
        AddEmote(emotes, 25, "HoHum", "IcoEmotesHoHum");
        AddEmote(emotes, 26, "Kissy", "IcoEmotesKissy");

        data.Emoticons = emotes.ToArray();

        Debug.Log("[EmoteExpander] Added 4 custom emotes with fixed IDs");
    }

    private static void AddEmote(
        List<EmoticonActionData.Emoticon> emotes,
        int id,
        string name,
        string icon)
    {
        // Extra safety: do not overwrite if ID already exists
        if (emotes.Any(e => e.ID == id))
            return;

        emotes.Add(new EmoticonActionData.Emoticon
        {
            ID = id,
            Name = name,
            Icon = icon,
            Texture = icon,
            Emitter = "PfPrtEmotes",
            Rollover = "",
            Locked = false
        });
    }
}
