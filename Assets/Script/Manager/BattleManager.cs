using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public enum BattleState
{
    Start,
    PlayerTurn,
    EnemyTurn,
    Win,
    Lose,
    End
}

public class BattleManager : MonoBehaviour
{
    public GameObject playerPrefab;

    public List<PlayerData> playerDataList = new List<PlayerData>();

    public List<Transform> spawnPosition = new List<Transform>();

    private List<BattleUnit> battleUnits = new();

    [SerializeField] private TurnOderManager turnOrderManager;

    private BattleUnit currentUnit;

    private void Start()
    {
        SpawnPlayer();

        turnOrderManager.InitializeTurnOrder(battleUnits);

        ExecuteTurn();
    }

    private void SpawnPlayer()
    {
        for(int i = 0; i < playerDataList.Count; i++)
        {
            GameObject playerObject = Instantiate(playerPrefab, spawnPosition[i].position, Quaternion.identity);

            BattleUnit battleUnit= playerObject.GetComponent<BattleUnit>();

            battleUnit.SetUp(playerDataList[i]);

            battleUnits.Add(battleUnit);
        }
    }

    private void Update()
    {
        if (currentUnit == null) return;

        // ここで、currentUnitの行動を処理するコードを追加
        if (Input.GetKeyDown(KeyCode.E))
        {
            NormalAttack();

            EndTurn();
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            SpecialAttack();

            EndTurn();
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            Defense();

            EndTurn();
        }
    }

    private void ExecuteTurn()
    {
        // Queueが空ならターン終了
        if (!turnOrderManager.HasNextUnit())
        {
            Debug.Log("ターン終了");

            return;
        }

        currentUnit = turnOrderManager.GetNextUnit();

        Debug.Log(currentUnit.playerData.GetString("playerName") + " のターン");

        ExecuteTurn();
    }

    private void NormalAttack()
    {
        Debug.Log("通常攻撃が実行されました");
    }

    private void SpecialAttack()
    {
        Debug.Log("特殊攻撃が実行されました");
    }

    private void Defense()
    {
        Debug.Log("防御が実行されました");
    }

    private void EndTurn()
    {
        currentUnit = null;
        ExecuteTurn();
    }
}
