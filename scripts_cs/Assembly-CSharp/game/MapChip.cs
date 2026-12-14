using data;
using ext.util;
using java.io;
using java.util;
using main;

namespace game;

public class MapChip
{
	private static AppData apdat_;

	public const int CHIP_EMPTY = 0;

	public const int CHIP_GROUND = 1;

	public const int FLAG_CONNECT = 1;

	public const int FLAG_HUMAN_APPEAR = 2;

	public const int FLAG_HELP_WAY = 4;

	public const int VIEWFLAG_EXPANDABLE = 1;

	public const int VIEWFLAG_ROUTE_NONE = 2;

	public const int OPEN_STATE_OPEN = 0;

	public const int OPEN_STATE_CLOSE = 1;

	public int openState_;

	private int frame_;

	public int flag_;

	private short[][] underStack_;

	public int expandableAreaId_;

	public sbyte xi_;

	public sbyte yi_;

	public sbyte floor_;

	public Map map_;

	private ChipModel model_;

	public Building building_;

	public int drawX_;

	public int drawY_;

	public int depth_;

	public short groundModel_;

	public short groundFrame_;

	public short landId_;

	public int minX_;

	public int maxX_;

	public int minY_;

	public int maxY_;

	public int minZ_;

	public int maxZ_;

	public bool visited_;

	public Vector<MapChip> mapchipsBehind_;

	public int viewFlag_;

	public int overwriteModelId_;

	public int overwriteFrame_;

	public int color_;

	public Vector<Building> connectedBuildings_;

	public bool connectedBuildingsCached_;

	public bool drawDynamic_;

	public MapChip()
	{
	}

	public MapChip(Map map)
	{
	}

	public MapChip(Map map, int floor, int xi, int yi)
	{
	}

	public void Init(Map map, int floor, int xi, int yi)
	{
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public ChipModel GetModel(bool building)
	{
		return null;
	}

	public int GetModelId()
	{
		return 0;
	}

	public int GetModelId(bool building)
	{
		return 0;
	}

	public int GetModelType()
	{
		return 0;
	}

	public int GetModelType(bool building)
	{
		return 0;
	}

	public void SetModelId(int id)
	{
	}

	public void SetModelId(int id, int frame)
	{
	}

	public Building GetBuilding()
	{
		return null;
	}

	public void SetBuilding(Building building)
	{
	}

	public int GetFrame()
	{
		return 0;
	}

	public int GetFrame(bool building)
	{
		return 0;
	}

	public void SetFrame(int frame)
	{
	}

	public int GetBuildFrame()
	{
		return 0;
	}

	public void BuildEnd()
	{
	}

	public void BuildEnd(bool skip)
	{
	}

	public void DestructEnd(bool update = true)
	{
	}

	public void DestructEnd(bool dust, bool update)
	{
	}

	public void InsertUnderStack(int model, int frame, int index)
	{
	}

	public bool CheckEqualUnderStack(int model)
	{
		return false;
	}

	public void AddUnderStack(int model, int frame)
	{
	}

	public void UpdateGround()
	{
	}

	public void RemoveUnderStack(int index)
	{
	}

	public int GetUnderStackSize()
	{
		return 0;
	}

	public short[] GetUnderStack(int index)
	{
		return null;
	}

	public bool CheckChild()
	{
		return false;
	}

	public MapChip GetParent()
	{
		return null;
	}

	public int GetHeight()
	{
		return 0;
	}

	public bool IsEmptyChip()
	{
		return false;
	}

	public int[] GetCenter()
	{
		return null;
	}

	public int[] GetCenter(int ofsX, int ofsY)
	{
		return null;
	}

	public bool Check(int flag)
	{
		return false;
	}

	public bool CheckView(int bits)
	{
		return false;
	}

	public void ViewFlagOn(int bits)
	{
	}

	public void ViewFlagOff(int bits)
	{
	}

	public bool IsConstructing()
	{
		return false;
	}

	public bool IsWanted()
	{
		return false;
	}

	public void Replace(int xi, int yi)
	{
	}

	public bool IsConnector()
	{
		return false;
	}

	public bool IsHumanAppearPoint()
	{
		return false;
	}

	public void UpdateAroundBonusParam()
	{
	}

	public bool IsDynamicDraw()
	{
		return false;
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
