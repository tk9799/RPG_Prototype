using UnityEngine;

public class PlayerInformation : MonoBehaviour
{
    [SerializeField] private PlayerData playerData;

    public PlayerData PlayerData => playerData;

    private void SetData(PlayerData newData)
    {
        playerData = newData;

        if (playerData == null)
        {
            Debug.LogError("PlayerData‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñB");
            return;
        }
    }
}
