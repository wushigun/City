using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using UnityEngine;

[System.Serializable]
public class Citizen 
{
    //生活部分
    public Family family;
	public Vector2 pos;
    public float age, health, illbility;
    public byte happiness;
	public purpose purpose;
	public Vector2 workPlace,homePlace;
}
public enum purpose
{
	Rest,
	Work
}
[System.Serializable]
public class Family
{
    public List<Citizen> citizens;

    public ResBuilding home;

    //经济部分
    public float wealth;
    public List<int> preferance;
    public int demandAddCountPerDay;
    public List<int> demand;

    ///<summary>获取到商店的最少花费的路径</summary>
    public List<visPoint> GetLeastCostPath(Item shopitem, out int leastCost)
    {
        leastCost = int.MaxValue;
        List<visPoint> shortestPath = new();
        List<ZoneType> zoneTypes = new()
            {
                ZoneType.LowServ,
                ZoneType.MidServ
            };
        var destinations =
        GameManager.gameManager.map.Where(pair => zoneTypes.Contains(pair.Value.zoneType));
        foreach (var pair in destinations)
        {
            List<visPoint> path = Navigation.navigation.SearchPath(home.pos, pair.Key);
            if (path.Count + GameManager.gameManager.shops[pair.Key].GetItemPrice(shopitem) < leastCost)
            {
                leastCost = path.Count;
                shortestPath = path;
            }
        }
        return shortestPath;
    }

    public int GetLeastCostPathLength(Item shopitem, out int leastCost)
    {
        return GetLeastCostPath(shopitem, out leastCost).Count;
    }

    //随机增加需求值
    public void RandomAddDemand()
    {
        float random = Random.value;
        List<float> probability = new(AllItem.allItem.items.Count);
        probability = probability.Select((x, order) =>
        {
            int cost;
            GetLeastCostPathLength(AllItem.allItem.items[order], out cost);
            //概率相对值 = 喜爱值 / (路费 + 价格)
            x /= cost;
            return x;
        }).ToList();
        float sum = probability.Sum();
        //概率 = 概率相对值 / 概率相对值总和
        probability = probability.Select(x => (float)x / sum).ToList();
        float sumProbability = 0;
        for (int i = 0; i < probability.Count; i++)
        {
            if (sumProbability <= random && random <= sumProbability + probability[i])
                demand[i]++;
            sumProbability += probability[i];
        }
    }
}

public class ResBuilding : Building
{

}

public class Building
{
    public GameObject building;
	public Vector2 pos;
}

enum EduLv//Education Level
{
    uneducated,
    I,
    II,
    IIIA,
    IIIB,
    IVA,
    IVB
}
