using ext.util;
using java.io;

namespace game;

public class ConstructArea
{
	public int type_;

	public int areaType_;

	public int areaId_;

	public int floor_;

	public int dir_;

	public int frame_;

	public Rect rect_;

	public ExpandableArea expandableArea_;

	private int expandableAreaId_;

	private int expandableAreaFloor_;

	public ConstructArea(int type, int areaType, int areaId, int floor, int dir, Rect rect, ExpandableArea expandableArea = null)
	{
	}

	public ConstructArea(int type, int areaType, int areaId, int floor, int dir, int xi, int yi, int width, int height, ExpandableArea expandableArea = null)
	{
	}

	public ConstructArea()
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void RestoreExpandableArea(Map map)
	{
	}
}
