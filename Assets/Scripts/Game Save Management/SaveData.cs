using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int version;
    public int totalGold = -1;

    public List<string> unlockedRuneIds = new List<string>();
}