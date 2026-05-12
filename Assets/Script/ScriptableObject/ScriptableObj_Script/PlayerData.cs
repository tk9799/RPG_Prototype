using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class IntEntry
{
    [Header("整数型の値を設定するための名前と値")]
    public string key;
    public int value;
}

[Serializable]
public class StringEntry
{
    [Header("文字列型の値を設定するための名前と値")]
    public string key;
    public string value;
}

[CreateAssetMenu(menuName ="ScriptableObject/PlayerData")]
public class PlayerData : ScriptableObject
{
    public int playerID;

    public List<IntEntry> playerIntEntries = new();

    public List<StringEntry> playerStringEntries = new();

    public int GetInt(string key, int defaultValue = 0)
    {
        var entry = playerIntEntries.Find(x => x.key == key);
        return entry != null ? entry.value : defaultValue;
    }

    public string GetString(string key, string defaultValue = "")
    {
        var entry = playerStringEntries.Find(x => x.key == key);
        return entry != null ? entry.value : defaultValue;
    }
}