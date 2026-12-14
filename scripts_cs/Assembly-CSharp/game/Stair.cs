using data;
using java.io;

namespace game;

public class Stair
{
	public const int TYPE_STAIR = 0;

	public const int TYPE_MINI_STAIR = 1;

	public const int TYPE_ELEVATOR = 2;

	public static readonly int[][] OFFSET_DOWN_STAIR_FRONT;

	public static readonly int[][] OFFSET_UP_STAIR_FRONT;

	public static readonly int[][] OFFSET_DOWN_STAIR_END;

	public static readonly int[][] OFFSET_UP_STAIR_END;

	public int type_;

	public int floor_;

	public int xi_;

	public int yi_;

	public int dir_;

	public int modelId_;

	public MapChip downStairStartChip_;

	public MapChip downStairEndChip_;

	public MapChip upStairStartChip_;

	public MapChip upStairEndChip_;

	public bool added_;

	public Stair()
	{
	}

	public Stair(int type, Building building, MapChip downStairStartChip, MapChip downStairEndChip, MapChip upStairStartChip, MapChip upStairEndChip)
	{
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public static int[] GetEscalatorOffset(int dir, int upDown, int startEnd, ChipModel model)
	{
		return null;
	}

	public MapChip GetEscalatorChip(int upDown, int startEnd)
	{
		return null;
	}

	public int[] GetEscalatorPos(int upDown, int startEnd)
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
