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
        if (!inEvent.Equals(RsResourceLoadEvent.COMPLETE))
            return;

        Inject();
    }

    // Called from the XML hook AND from the pager; safe to call repeatedly
    public static void Inject()
    {
        var data = EmoticonActionData._EmoticonActionData;
        if (data == null || data.Emoticons == null)
            return;

        List<EmoticonActionData.Emoticon> emotes = data.Emoticons.ToList();
        int before = emotes.Count;

        AddEmote(emotes, 5, "Devilish", "IcoEmotesDevil");
        AddEmote(emotes, 24, "GreatWink", "IcoEmotesGreatWink");
        AddEmote(emotes, 25, "HoHum", "IcoEmotesHoHum");
        AddEmote(emotes, 26, "Kissy", "IcoEmotesKissy");

        AddEmote(emotes, 27, "Bell", "IcoEmotesBell");
        AddEmote(emotes, 28, "Bird", "IcoEmotesBird");
        AddEmote(emotes, 29, "Bomb", "IcoEmotesBomb");
        AddEmote(emotes, 30, "Books", "IcoEmotesBooks");
        AddEmote(emotes, 31, "Bubble Fish", "IcoEmotesBubbleFish");
        AddEmote(emotes, 32, "Butterfly", "IcoEmotesButterfly");
        AddEmote(emotes, 33, "Cake", "IcoEmotesCake");
        AddEmote(emotes, 34, "Camera", "IcoEmotesCamera");
        AddEmote(emotes, 35, "Candy", "IcoEmotesCandy");
        AddEmote(emotes, 36, "Cherries", "IcoEmotesCherries");
        AddEmote(emotes, 37, "Clock", "IcoEmotesClock");
        AddEmote(emotes, 38, "Clover", "IcoEmotesClover");
        AddEmote(emotes, 39, "Cookie", "IcoEmotesCookie");
        AddEmote(emotes, 40, "Daisy", "IcoEmotesDaisy");
        AddEmote(emotes, 41, "Donut", "IcoEmotesDonut");
        AddEmote(emotes, 42, "Drum", "IcoEmotesDrum");
        AddEmote(emotes, 43, "Emote", "IcoEmotesEmote");
        AddEmote(emotes, 44, "Envelope", "IcoEmotesEnvelope");
        AddEmote(emotes, 45, "Exclamation", "IcoEmotesExclamationPoint");
        AddEmote(emotes, 46, "Fish", "IcoEmotesFish");
        AddEmote(emotes, 47, "Flower", "IcoEmotesFlower");
        AddEmote(emotes, 48, "French Fries", "IcoEmotesFrenchFries");
        AddEmote(emotes, 49, "Fried Egg", "IcoEmotesFriedEgg");
        AddEmote(emotes, 50, "Gem", "IcoEmotesGem");
        AddEmote(emotes, 51, "Ghost", "IcoEmotesGhost");
        AddEmote(emotes, 52, "Gift Box", "IcoEmotesGiftBox");
        AddEmote(emotes, 53, "Good Happy", "IcoEmotesGoodHappy");
        AddEmote(emotes, 54, "Green Apple", "IcoEmotesGreenApple");
        AddEmote(emotes, 55, "Hamburger", "IcoEmotesHamburger");
        AddEmote(emotes, 56, "Heart", "IcoEmotesHeart");
        AddEmote(emotes, 57, "Horn", "IcoEmotesHorn");
        AddEmote(emotes, 58, "Hot Dog", "IcoEmotesHotDog");
        AddEmote(emotes, 59, "House", "IcoEmotesHouse");
        AddEmote(emotes, 60, "Ice Cream", "IcoEmotesIcecream");
        AddEmote(emotes, 61, "Kitty", "IcoEmotesKitty");
        AddEmote(emotes, 62, "Ladybug", "IcoEmotesLadybug");
        AddEmote(emotes, 63, "Laptop", "IcoEmotesLaptop");
        AddEmote(emotes, 64, "Leaf", "IcoEmotesLeaf");
        AddEmote(emotes, 65, "Lightning", "IcoEmotesLightningBolt");
        AddEmote(emotes, 66, "Lollipop", "IcoEmotesLolipop");
        AddEmote(emotes, 67, "Magnet", "IcoEmotesMagnet");
        AddEmote(emotes, 68, "Magnifying Glass", "IcoEmotesMagnifyingGlass");
        AddEmote(emotes, 69, "Mitten", "IcoEmotesMitten");
        AddEmote(emotes, 70, "Moon", "IcoEmotesMoon");
        AddEmote(emotes, 71, "Mouse", "IcoEmotesMouse");
        AddEmote(emotes, 72, "Muffin", "IcoEmotesMuffin");
        AddEmote(emotes, 73, "Mushroom", "IcoEmotesMushroom");
        AddEmote(emotes, 74, "Music Note", "IcoEmotesMusicNote");
        AddEmote(emotes, 75, "No Good", "IcoEmotesNoGood");
        AddEmote(emotes, 76, "Orange", "IcoEmotesOrange");
        AddEmote(emotes, 77, "Pancakes", "IcoEmotesPancakes");
        AddEmote(emotes, 78, "Pansy", "IcoEmotesPansy");
        AddEmote(emotes, 79, "Peach", "IcoEmotesPeach");
        AddEmote(emotes, 80, "Pear", "IcoEmotesPear");
        AddEmote(emotes, 81, "Pie", "IcoEmotesPie");
        AddEmote(emotes, 82, "Pizza", "IcoEmotesPizza");
        AddEmote(emotes, 83, "Popcorn", "IcoEmotesPopcorn");
        AddEmote(emotes, 84, "Pumpkin", "IcoEmotesPumpkin");
        AddEmote(emotes, 85, "Puppy", "IcoEmotesPuppy");
        AddEmote(emotes, 86, "Queen", "IcoEmotesQueen");
        AddEmote(emotes, 87, "Question", "IcoEmotesQuestionMark");
        AddEmote(emotes, 88, "Rose", "IcoEmotesRose");
        AddEmote(emotes, 89, "Santa", "IcoEmotesSanta");
        AddEmote(emotes, 90, "Shield", "IcoEmotesShield");
        AddEmote(emotes, 91, "Shopping Cart", "IcoEmotesShoppingCart");
        AddEmote(emotes, 92, "Skull", "IcoEmotesSkull");
        AddEmote(emotes, 93, "Snowflake", "IcoEmotesSnowFlake");
        AddEmote(emotes, 94, "Sock", "IcoEmotesSock");
        AddEmote(emotes, 95, "Spaceship", "IcoEmotesSpaceship");
        AddEmote(emotes, 96, "Star", "IcoEmotesStar");
        AddEmote(emotes, 97, "Starfish", "IcoEmotesStarfish");
        AddEmote(emotes, 98, "Stopwatch", "IcoEmotesStopWatch");
        AddEmote(emotes, 99, "Sun", "IcoEmotesSun");
        AddEmote(emotes, 100, "Taco", "IcoEmotesTaco");
        AddEmote(emotes, 101, "Trophy", "IcoEmotesTrophy");
        AddEmote(emotes, 102, "Turkey", "IcoEmotesTurkey");

        if (emotes.Count != before)
        {
            data.Emoticons = emotes.ToArray();
            EmoticonExpanderPlugin.Log.LogInfo("Added " + (emotes.Count - before) + " emotes");
        }
    }

    private static void AddEmote(
        List<EmoticonActionData.Emoticon> emotes,
        int id,
        string name,
        string icon)
    {
        // Do not overwrite if ID already exists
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