using ext.util;
using java.io;

namespace game;

public class Area
{
	public int id_;

	public int floor_;

	public Rect rect_;

	public int xi
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int yi
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Area()
	{
	}

	public Area(int id, int floor, int xi, int yi, int width, int height)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
