using System;

[Serializable]
public class NPCResponseData
{
    public string reply;
    public int trust_delta;      // -1, 0, 1
    public string mood;          // calm | nervous | defensive | friendly
    public string unlock_clue;   // none | locker_hint_04 | locker_hint_12 | camcorder_rumor
}