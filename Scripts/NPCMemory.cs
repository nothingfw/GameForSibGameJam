using Godot;
using System.Collections.Generic;

public partial class NPCMemory : Node
{
    public static Dictionary<string, bool> DialogueFlags = new Dictionary<string, bool>();
    public static void SetFlag(string key, bool value = true)
    {
        DialogueFlags[key] = value;
    }

    public static bool GetFlag(string key)
    {
        return DialogueFlags.ContainsKey(key) && DialogueFlags[key];
    }
}