using java.io;
using java.util;

namespace game;

public class Platform : ExpandableArea
{
	public const int NO_ROUTE = -1;

	public const int WAITING_NUM_MAX = 3;

	public int platformNo_;

	public int dir_;

	private int route_;

	private int[] waitingHumanNums_;

	private static Vector<MapChip> mapchips_tmp;

	private Map map_;

	public int Route
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	static Platform()
	{
	}

	public Platform(Map map)
	{
	}

	public Platform(Map map, int areaId, int floor, int xi, int yi, int width, int height, int dir)
	{
	}

	public int GetLength()
	{
		return 0;
	}

	public int GetXi()
	{
		return 0;
	}

	public bool IsFull()
	{
		return false;
	}

	public MapChip GetRandomWaitingMapChip(bool emptyOnly)
	{
		return null;
	}

	public MapChip GetRandomWaitingMapChip()
	{
		return null;
	}

	public void AddWaitingNum(int xi)
	{
	}

	public void SubWaitingNum(int xi)
	{
	}

	public int GetLandId()
	{
		return 0;
	}

	public override int GetAreaType()
	{
		return 0;
	}

	public override int GetDir()
	{
		return 0;
	}

	public int TotalFare()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
