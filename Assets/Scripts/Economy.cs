using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Economy : MonoBehaviour
{
    public float LowResDemend;
	public List<GameObject> Buildings;
	public GameObject LowResBuilding;
	public GameManager GameManager;
	public void Build(Vector3 position)
	{
		GameObject go = Instantiate(LowResBuilding,
			//new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z))
			new Vector3(position.y+0.5f,0,position.x+0.5f)
			,Quaternion.identity);
		Buildings.Add(go);
		LowResDemend--;
		GameManager.AddCitizen(position);
	}
	public void AddLowResDemend(float value)
	{
		LowResDemend+=value;
		if(LowResDemend>=1f)
		{
			List<Vector2> Res = GameManager.FindZoneType(ZoneType.LowRes);
			if(Res.Count != 0)
				Build(Res[Random.Range(0,Res.Count)]);
		}
	}

	

}
[System.Serializable]
public class Shop
{
	public Vector2 position;
	public List<Item> shoppingItem;
	public List<int> storage;
	public int lastDemand, nowDemand, nowProduct;
	public List<int> prices;
	public int GetItemPrice(Item item)
	{
		return prices[shoppingItem.IndexOf(item)];
	}
}