using ext.util;
using java.io;

namespace game;

public class Floor
{
	public MapChip[][] mapchips_;

	public int openedAreasNum_;

	public Map map_;

	public int floorNo_;

	public int lotLeft_;

	public int lotTop_;

	public int lotRight_;

	public int lotBottom_;

	public int originalWidth_;

	public int originalHeight_;

	public Floor(Map map, int floorNo)
	{
	}

	public Floor(Map map, int floorNo, int width, int height)
	{
	}

	private void Init(Map map, int floorNo, int width, int height)
	{
	}

	private void UpdateLot()
	{
	}

	public void AddLotPos(int left, int top)
	{
	}

	private void UpdateLot(int left, int right, int width, int height)
	{
	}

	public MapChip GetConnectChip(int anchor)
	{
		return null;
	}

	public void Resize(int width, int height, bool shouldUpdateLot = true)
	{
	}

	public void Replace(int srcOffX, int srcOffY, int dstOffX, int dstOffY)
	{
	}

	public MapChip GetMapChip(int ax, int ay)
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream input)
	{
	}

	public void Load(StringArrayStream sa)
	{
	}
}
