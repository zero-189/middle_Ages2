using System.Collections.Generic;
using UnityEngine;

public static class WeaponCollection
{
    private const string Key = "CollectedWeapons";
    private static HashSet<string> cache;

    private static HashSet<string> Collected
    {
        get
        {
            if (cache == null) Load();
            return cache;
        }
    }

    public static int Count => Collected.Count;

    public static bool IsUnlocked(WeaponData weapon)
    {
        return weapon != null && Collected.Contains(weapon.name);
    }

    public static void Unlock(WeaponData weapon)
    {
        if (weapon == null) return;
        if (!Collected.Add(weapon.name)) return; // уже была в коллекции

        Save();
    }

    public static void Reset()
    {
        cache = new HashSet<string>();
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }

    private static void Load()
    {
        cache = new HashSet<string>();

        string raw = PlayerPrefs.GetString(Key, "");
        if (string.IsNullOrEmpty(raw)) return;

        foreach (string part in raw.Split(';'))
        {
            string id = part.Trim();
            if (id.Length > 0)
                cache.Add(id);
        }
    }

    private static void Save()
    {
        PlayerPrefs.SetString(Key, string.Join(";", cache));
        PlayerPrefs.Save();
    }
}