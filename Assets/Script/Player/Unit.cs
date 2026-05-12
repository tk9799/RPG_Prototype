using UnityEngine;

public class Unit : MonoBehaviour
{
    public PlayerData playerData;

    public int CurrentCON { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentCON = playerData.GetInt("CON");
    }

    public int GetSpeed()
    {
        return playerData.GetInt("DEX");
    }
}
