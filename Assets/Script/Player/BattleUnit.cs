using UnityEngine;

public class BattleUnit : MonoBehaviour
{
    public PlayerData playerData;

    public int GetSpeed()
    {
        return playerData.GetInt("DEX");
    }

    public void SetUp(PlayerData data)
    {
        playerData = data;

        Debug.Log(data.GetString("Name"));
    }
}
