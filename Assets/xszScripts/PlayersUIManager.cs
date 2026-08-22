using System.Collections.Generic;
using UnityEngine;

public class PlayersUIManager : MonoBehaviour
{
    [SerializeField] private List<PlayerHUD> playerHUDs = new List<PlayerHUD>();

    private Dictionary<int, PlayerHUD> hudMap = new Dictionary<int, PlayerHUD>();

    private void Awake()
    {
        hudMap.Clear();

        foreach (var hud in playerHUDs)
        {
            if (hud == null) continue;

            if (!hudMap.ContainsKey(hud.playerId))
            {
                hudMap.Add(hud.playerId, hud);
            }
        }
    }

    public void OnPlayerPickUp(int playerId, PillowType pillowType)
    {
        if (hudMap.TryGetValue(playerId, out var hud))
        {
            hud.ShowPickup(pillowType);
        }
    }

    public void OnPlayerThrow(int playerId)
    {
        if (hudMap.TryGetValue(playerId, out var hud))
        {
            hud.ShowThrow();
        }
    }

    public void OnPlayerHealthChanged(int playerId, int health)
    {
        if (hudMap.TryGetValue(playerId, out var hud))
        {
            hud.SetHealth(health);
        }
    }
}