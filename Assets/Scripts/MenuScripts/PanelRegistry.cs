using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public struct PanelEntry
{
    public string id;
    public BaseMenuPanel panel;
}

public sealed class PanelRegistry : MonoBehaviour
{
    [SerializeField] private List<PanelEntry> entries = new();

    private Dictionary<string, IMenuPanel> _map;

    private void Awake()
    {
        _map = entries
            .Where(e => e.panel != null && !string.IsNullOrWhiteSpace(e.id))
            .ToDictionary(e => e.id, e => (IMenuPanel)e.panel);
    }

    public bool TryGet(string id, out IMenuPanel panel) => _map.TryGetValue(id, out panel);
    public IEnumerable<IMenuPanel> All() => _map.Values;
}
