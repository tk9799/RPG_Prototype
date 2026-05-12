using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TurnOderManager : MonoBehaviour
{
    private Queue<BattleUnit> turnQueue = new Queue<BattleUnit>();

    public void InitializeTurnOrder(List<BattleUnit> units)
    {
        // OrderByDescendingを使い、スピードの高い順に並べ替える
        List<BattleUnit> sortedUnits = units.OrderByDescending(unit => unit.GetSpeed()).ToList();

        turnQueue = new Queue<BattleUnit>(sortedUnits);
    
        foreach(BattleUnit unit in sortedUnits)
        {
            Debug.Log(unit.playerData.GetString("playerName"));
        }
    }

    public BattleUnit GetNextUnit()
    {
        //if (turnQueue.Count == 0)
        //{
        //    // キューが空なら、再初期化
        //    InitializeTurnOrder(allUnits.Cast<BattleUnit>().ToList());
        //}

        return turnQueue.Dequeue();
    }

    public bool HasNextUnit()
    {
        return turnQueue.Count > 0;
    }
}
