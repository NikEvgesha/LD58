using System;
using UnityEngine;

internal enum UpgradeTrack { Lantern, Health, Resolve }

// Lives with SaveManager, independently of the current floor and its inventory.
internal sealed class PermanentUpgrades
{
    static readonly int[] Prices = { 50, 110, 200 };
    static readonly string[] Keys = { "Upgrades.Lantern", "Upgrades.Health", "Upgrades.Resolve" };
    readonly int[] ranks = new int[Keys.Length];

    public static int MaxRank => Prices.Length;
    public event Action<UpgradeTrack> Purchased;

    public PermanentUpgrades()
    {
        for (int i = 0; i < ranks.Length; i++)
            ranks[i] = Mathf.Clamp(PlayerPrefs.GetInt(Keys[i], 0), 0, MaxRank);
    }

    public int Rank(UpgradeTrack track) => ranks[(int)track];

    public int Price(UpgradeTrack track)
    {
        int rank = Rank(track);
        return rank == MaxRank ? 0 : Prices[rank];
    }

    public static float FocusSeconds(int rank) => (12 - rank) * .1f;
    public static int HealthBonus(int rank) => 10 * rank;
    public static int ResolveBonus(int rank) => 20 * rank;

    public bool TryBuy(UpgradeTrack track)
    {
        if (!G.Game.IsSurface || !G.IsPaused) return false;
        int price = Price(track);
        if (price == 0 || !G.Currency.RemoveCurrency(price)) return false;

        // RemoveCurrency has already staged Coins. Flush both values in the same save.
        int index = (int)track;
        PlayerPrefs.SetInt(Keys[index], ++ranks[index]);
        PlayerPrefs.Save();
        Purchased?.Invoke(track);
        return true;
    }
}
