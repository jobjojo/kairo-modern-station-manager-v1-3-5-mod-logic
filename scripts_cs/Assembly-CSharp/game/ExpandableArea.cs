using ext.util;
using java.io;
using main;

namespace game;

public abstract class ExpandableArea
{
	private static AppData apdat_;

	public const int EXPAND_WIDTH = 4;

	public const int TYPE_PLATFORM = 0;

	public const int TYPE_FLOOR_AREA = 1;

	protected Area area_;

	protected Rect rect_;

	public Rect[] expandableRects_;

	public int areaId_
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int floor_
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int xi_
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int yi_
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int width_
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int height_
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Rect RectLeftUpBase => null;

	static ExpandableArea()
	{
	}

	public ExpandableArea()
	{
	}

	public ExpandableArea(Map map, int id, int floor, int xi, int yi, int width, int height)
	{
	}

	private void Init(Map map)
	{
	}

	public void ClampWidth(Map map, int dir)
	{
	}

	public bool IsEnableArea(Map map, Rect rect, int xi)
	{
		return false;
	}

	public Rect GetExpandableRect(int xi, int yi)
	{
		return null;
	}

	public int LookUpDirInExpandableRect(int xi, int yi)
	{
		return 0;
	}

	public bool Contains(int xi, int yi)
	{
		return false;
	}

	public abstract int GetAreaType();

	public abstract int GetDir();

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}
}
