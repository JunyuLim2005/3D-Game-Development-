// GameProgressManager.cs
using UnityEngine;
using System.Collections.Generic;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance;
    private HashSet<string> interactedIDs = new HashSet<string>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // ✨ 保证重启场景时不消失
        }
        else { Destroy(gameObject); }
    }

    public void Record(string id) { if (!interactedIDs.Contains(id)) interactedIDs.Add(id); }
    public bool HasBeenTaken(string id) { return interactedIDs.Contains(id); }
}