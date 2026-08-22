using UnityEngine;

public class UIInputTest : MonoBehaviour
{
    [SerializeField] private PlayersUIManager playersUIManager;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            playersUIManager.OnPlayerPickUp(1, PillowType.Normal);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            playersUIManager.OnPlayerPickUp(1, PillowType.Bomb);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            playersUIManager.OnPlayerPickUp(1, PillowType.Ice);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            playersUIManager.OnPlayerThrow(1);
        }
    }
}