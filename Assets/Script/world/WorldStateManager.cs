using System.Collections.Generic;
using UnityEngine;

public class WorldStateManager : MonoBehaviour
{
    private readonly HashSet<string> persistedStates = new HashSet<string>();

    private void Awake()
    {
        ServiceLocator.Register(this);
    }

    private void OnDestroy()
    {
        ServiceLocator.Unregister<WorldStateManager>();
    }

    public void SaveState(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            persistedStates.Add(id);
        }
    }

    public bool HasState(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        return persistedStates.Contains(id);
    }
    
    public void ClearStates()
    {
        persistedStates.Clear();
    }
}
