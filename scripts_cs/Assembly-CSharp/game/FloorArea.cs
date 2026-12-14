using ext.util;

namespace game;

public class FloorArea : ExpandableArea
{
	public FloorArea()
	{
	}

	public FloorArea(Map map, int id, int floor, int xi, int yi, int width, int height)
	{
	}

	public FloorArea(Map map, int id, int floor, Rect rect)
	{
	}

	public override int GetAreaType()
	{
		return 0;
	}

	public override int GetDir()
	{
		return 0;
	}
}
