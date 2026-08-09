using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public static GameManager gameManager;

	public GameObject Building;
	public Dictionary<Vector2,Tile> map = new Dictionary<Vector2,Tile>();
	public Dictionary<Vector2,RoadTile> Rmap = new Dictionary<Vector2,RoadTile>();
	public Dictionary<Vector2, Shop> shops = new();
	public int width,height;
	public Color RRoad,DRoad,LRoad,URoad,nRoad;
	public Color Resident, Industry, Service;
	public Color preRoadColor;
	public Renderer mapRenderer;
	public Navigation Navigation;
	
	public Dictionary<Family,Citizen> Families = new();

	public Dictionary<Citizen, Vector2> Citmap;
	public Economy Economy;
	public Camera Camera;
	
	int mode=0;
	
	void Start() {
		gameManager = this;
		for(int i=0;i<width;i++)
		{
			for(int j=0;j<height;j++)
			{
				Tile m_tile = new Tile();
				map.Add(new Vector2(i,j),m_tile);
			}
		}//init map info
	}
	Vector2 before = new(-1, -1);
	float time = 0;
	public float timeScale = 2f;
    public void Update() {
		switch(mode)
		{
			//道路
			case 0:
				BuildRoad();
				DestroyRoad();
				break;
			default:
				ChangeZone(mode-1);
				CancleZone(mode-1);
				break;
		}
		if(time >= timeScale)
		{
			ChangeCitizenState();
			Economy.AddLowResDemend(0.5f);
			time = 0;
		}
		DrawMap();
		time += Time.deltaTime;
	}
	
	public void ChangeCitizenState() {
		for(int i = 0;i<Families.Values.ToList().Count;i++)
		{
			switch(Families.Values.ToList()[i].purpose)
			{
				case purpose.Work:
					if(Families.Values.ToList()[i].workPlace!=new Vector2(-1,-1))
					{
						List<visPoint> path = Navigate(
						Families.Values.ToList()[i].pos,Families.Values.ToList()[i].workPlace);
						if(path!=null && path.Count>=2){
							Families.Values.ToList()[i].pos = path[path.Count-2].pos;
						}
						else
							Families.Values.ToList()[i].purpose=purpose.Rest;
					}
					else
					{
						DistributeRandomWork(i);
					}
					break;
				case purpose.Rest:
					if(Families.Values.ToList()[i].homePlace!=new Vector2(-1,-1))
					{
						List<visPoint> path = Navigate(
						Families.Values.ToList()[i].pos,Families.Values.ToList()[i].homePlace);
						if(path!=null && path.Count>=2)
							Families.Values.ToList()[i].pos = path[path.Count-2].pos;
						else
							Families.Values.ToList()[i].purpose=purpose.Work;
					}
					else
					{
						DistributeRandomHome(i);
					}
					break;
			}
		}
	}

	public int GetCitizensCount(Vector2 pos) { 
		int count = 0;
		foreach (Citizen citizen in Citmap.Keys)
		{
			if(Citmap[citizen]==pos)
				count++;
		}
		return count;
	}
	
	///<summary>导航</summary>
	public List<visPoint> Navigate(Vector2 start,Vector2 end) {
		Navigation.UpdatePoints(Rmap);
		return Navigation.SearchPath(start,end);
	}

	///<summary>绘制地图</summary>
	public void DrawMap()
	{

		Texture2D texture = new Texture2D(width, height);
		Color[] colorMap = new Color[height * width];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				colorMap[i * width + j] = view ? Amount(i, j) : NormalView(i, j);
			}
		}
		if (preRoad.Count > 0)
			for (int i = 0; i < preRoad.Count; i++)
				colorMap[(int)(preRoad[i].x * width + preRoad[i].y)] = preRoadColor; ;
		texture.filterMode = FilterMode.Point;
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.SetPixels(colorMap);
		texture.Apply();

		mapRenderer.sharedMaterial.mainTexture = texture;

		mapRenderer.transform.localScale = new Vector3(width / 10, 1, height / 10);
		mapRenderer.transform.position = new Vector3(width / 2, 0, height / 2);

		Camera.cullingMask = view ? 1 << 0 | 1 << 1 | 1 << 2 | 1 << 4 | 1 << 5
								  : 1 << 0 | 1 << 1 | 1 << 2 | 1 << 4 | 1 << 5 | 1 << 6;
	}

	List<Vector2> preRoad = new();

	///<summary>铺路</summary>
	public void BuildRoad() {
		if (Input.GetMouseButtonDown(0))
		{
				//道路开始规划
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				RaycastHit hit;
				if (Physics.Raycast(ray, out hit))
				{
					if (hit.collider.gameObject.tag == "map")
					{
						//Instantiate(Building,new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z)),Quaternion.identity);
						before = new(Mathf.Floor(hit.point.z), Mathf.Floor(hit.point.x));
					}
				}
        }
		if(Input.GetMouseButton(0) && before != new Vector2(-1, -1))
		{
			//预览
			preRoad.Clear();
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hit;
			if (Physics.Raycast(ray, out hit))
			{
				if (hit.collider.gameObject.tag == "map")
				{
					//Instantiate(Building,new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z)),Quaternion.identity);
					Vector2 p = new(Mathf.Floor(hit.point.z), Mathf.Floor(hit.point.x));
					Vector2 d = p - before;
					if (Mathf.Abs(d.x) >= Mathf.Abs(d.y))
					{
						if (d.x >= 0)
							for (float x = before.x; x <= p.x; x++)
								preRoad.Add(new(x, before.y));
						else
							for (float x = before.x; x >= p.x; x--)
								preRoad.Add(new(x, before.y));

                    }
					else
					{
						if (d.y >= 0)
							for (float y = before.y; y <= p.y; y++)
								preRoad.Add(new(before.x, y));
						else
							for (float y = before.y; y >= p.y; y--)
								preRoad.Add(new(before.x, y));
					}
				}
			}
		}
		if (Input.GetMouseButtonUp(0) && before != new Vector2(-1, -1))
		{
                //道路规划结束，开始建筑
                before = new Vector2(-1, -1);
                foreach (Vector2 position in preRoad)
                    if (!Rmap.ContainsKey(position))
                        Rmap.Add(position, new RoadTile());
                preRoad.Clear();
        }
	}
	
	public void DistributeRandomWork(int order) {
		List<Vector2> Ind = FindZoneType(ZoneType.LowInd);
		if(Ind.Count<=0)
		{
			Families.Values.ToList()[order].workPlace = new Vector2(-1,-1);
			return;
		}
		Families.Values.ToList()[order].workPlace = GetCloseToRoad(Ind[Random.Range(0,Ind.Count)]);
	}
	
	public void DistributeRandomHome(int order) {
		List<Vector2> Res = FindZoneType(ZoneType.LowRes);
		if(Res.Count<=0)
		{
			Families.Values.ToList()[order].homePlace = new Vector2(-1,-1);
			return;
		}
		Families.Values.ToList()[order].homePlace = GetCloseToRoad(Res[Random.Range(0,Res.Count)]);
	}
	
	public List<Vector2> FindZoneType(ZoneType zt) {
		List<Vector2> zone = new List<Vector2>();
		foreach(Vector2 t in map.Keys)
		{
			if(map[t].zoneType == zt)
				zone.Add(t);
		}
		return zone;
	}
	
	//<summary>毁路</summary>
	public void DestroyRoad() {
		if(Input.GetMouseButton(1))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hit;
			if(Physics.Raycast(ray,out hit))
			{
				if(hit.collider.gameObject.tag=="map")
				{
					//Instantiate(Building,new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z)),Quaternion.identity);
					Vector2 p =new Vector2(Mathf.Floor(hit.point.z),Mathf.Floor(hit.point.x));
					if(Rmap.ContainsKey(p))
					{
						if(Rmap[p].LC && Rmap.ContainsKey(p+Vector2.left))
							Rmap[p+Vector2.left].RC=false;
						if(Rmap[p].RC && Rmap.ContainsKey(p+Vector2.right))
							Rmap[p+Vector2.right].LC=false;
						if(Rmap[p].DC && Rmap.ContainsKey(Vector2.down))
							Rmap[p+Vector2.down].UC=false;
						if(Rmap[p].UC && Rmap.ContainsKey(p+Vector2.up))
							Rmap[p+Vector2.up].DC=false;
						Rmap.Remove(p);
					}
				}
			}
		}
	}
	
	//获取靠近的路面
	public Vector2 GetCloseToRoad(Vector2 pos) {
		if(Rmap.ContainsKey(pos+Vector2.right))
			return pos+Vector2.right;
		if(Rmap.ContainsKey(pos+Vector2.down))
			return pos+Vector2.down;
		if(Rmap.ContainsKey(pos+Vector2.up))
			return pos+Vector2.up;
		if(Rmap.ContainsKey(pos+Vector2.left))
			return pos+Vector2.left;
		return new Vector2(-1,-1);
	}
	
	//<summary>规划区域</summary>
	public void ChangeZone(int order) {
		if(Input.GetMouseButton(0))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hit;
			if(Physics.Raycast(ray,out hit))
			{
				if(hit.collider.gameObject.tag=="map")
				{
					//Instantiate(Building,new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z)),Quaternion.identity);
					Vector2 p =new Vector2(Mathf.Floor(hit.point.z),Mathf.Floor(hit.point.x));
					if(GetCloseToRoad(p)!=new Vector2(-1,-1) && map[p].zoneType != (ZoneType)order && !Rmap.ContainsKey(p))
					{
						map[p].zoneType = (ZoneType)order;
						AddCitizen(p);
						if((ZoneType)order==ZoneType.LowRes)
						{
							shops.Add(p, new Shop() { position = p });
						}
					}
				}
			}
		}
	}
	
	public void AddCitizen(Vector2 p){
		Family f = new();
		Citizen c = new();
		c.pos = GetCloseToRoad(p);
		c.purpose = purpose.Work;
		c.homePlace = GetCloseToRoad(p);
		Families.Add(f,c);
		DistributeRandomWork(Families.Values.ToList().Count-1);
	}
	
	//<summary>取消规划</summary>
	public void CancleZone(int order) {
		if(Input.GetMouseButton(1))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hit;
			if(Physics.Raycast(ray,out hit))
			{
				if(hit.collider.gameObject.tag=="map")
				{
					//Instantiate(Building,new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z)),Quaternion.identity);
					Vector2 p =new Vector2(Mathf.Floor(hit.point.z),Mathf.Floor(hit.point.x));
					map[p].zoneType = ZoneType.Null;
				}
			}
		}
	}
	
	public int Statistics(Vector2 pos) {
		int count = 0;
		foreach(Citizen Cit in Families.Values.ToList())
		{
			if(Cit.pos == pos)
				count++;
		}
		return count;
	}
	
	public int GetMaxPeople() {
		int value = 0;
		for(int i=0;i<width;i++)
		{
			for(int j=0;j<height;j++)
			{
				int count = Statistics(new Vector2(i,j));
				value = Mathf.Max(value,count);
			}
		}
		return value;
	}
	
	bool view;
	public void View(){
		view = !view;
	}
	
	public Color NormalView(int i,int j){
		if(Rmap!=null)
		{
			Vector2 p = new Vector2(i,j);
			if(map[p].zoneType==ZoneType.LowRes)
				return Resident;
			if(map[p].zoneType==ZoneType.LowInd)
				return Industry;
            if (map[p].zoneType == ZoneType.LowServ)
                return Service;
            if (Rmap.ContainsKey(p))
			{
				Color c = Color.black;
				if(Rmap[p].DC)
					c+=DRoad;
				if(Rmap[p].LC)
					c+=LRoad;
				if(Rmap[p].RC)
					c+=RRoad;
				if(Rmap[p].UC)
					c+=URoad;
				return c;
			}
			else
				return nRoad;
		}
		return nRoad;
	}
	
	public Color Amount(int i,int j) {
		/*Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		RaycastHit hit;
		if(Physics.Raycast(ray,out hit))
		{
			if(hit.collider.gameObject.tag=="map")
			{
				//Instantiate(Building,new Vector3(Mathf.Floor(hit.point.x),0,Mathf.Floor(hit.point.z)),Quaternion.identity);
				Vector2 p =new Vector2(Mathf.Floor(hit.point.z),Mathf.Floor(hit.point.x));
				Debug.Log(Statistics(p));
			}
		}*/
		int count = Statistics(new Vector2(i,j));
		int maxcount = GetMaxPeople();
		return maxcount > 0 ? Color.Lerp(Color.white, Color.green, (float)count / (float)maxcount) : Color.white;
	}
	
	//0--道路 n--第n-1个区域
	public void changeBuildMode(int order) {
		mode = order;
	}
}