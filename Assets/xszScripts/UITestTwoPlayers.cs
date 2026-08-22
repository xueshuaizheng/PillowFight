using UnityEngine;

public class UITestTwoPlayers : MonoBehaviour
{
    [SerializeField] private PlayersUIManager playersUIManager;

    private int p1Health = 3;
    private int p2Health = 3;

    private void Update()
    {
        // Player 1 pillow
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playersUIManager.OnPlayerPickUp(1, PillowType.Normal);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            playersUIManager.OnPlayerThrow(1);
        }

        // Player 2 pillow
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playersUIManager.OnPlayerPickUp(2, PillowType.Bomb);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            playersUIManager.OnPlayerThrow(2);
        }

        // Player 1 health
        if (Input.GetKeyDown(KeyCode.A))
        {
            p1Health = Mathf.Clamp(p1Health - 1, 0, 3);
            playersUIManager.OnPlayerHealthChanged(1, p1Health);
        }

        // Player 2 health
        if (Input.GetKeyDown(KeyCode.S))
        {
            p2Health = Mathf.Clamp(p2Health - 1, 0, 3);
            playersUIManager.OnPlayerHealthChanged(2, p2Health);
        }
    }
}