using data;
using ext.util;
using java.io;
using java.util;
using main;

namespace game;

public class Building
{
	public const int EQUIPMENT_SLOT_MAX = 10;

	public const int EQUIPMENT_SLOT_EMPTY = -1;

	public const int AROUND_RANGE = 2;

	private const int QUALITY_MIN = 1;

	private const int STOCK_MIN = 1;

	private const int CHARGE_MIN = 1;

	private const int FARE_MIN = 0;

	private const int RENT_MIN = 1;

	public const int REWARD_NONE = 0;

	public const int REWARD_MONEY = 1;

	public const int REWARD_POINT = 2;

	public const int REWARD_PRESENT = 3;

	public const int REWARD_POPULATION = 4;

	public const int REWARD_FACILITY = 5;

	public const int REWARD_GAUGE_HIDE_FRAME = 15;

	public const int REWARD_BUF_NOW = 0;

	public const int REWARD_BUF_VALUE = 1;

	public const int REWARD_BUF_FRAME = 2;

	private const int APPLY_FRAME = 100;

	public const int NARROW_PARAM_DOWN_RATE = 90;

	public const int BAD_LOCATION_PARAM_DOWN_RATE = 30;

	private static AppData apdat_;

	private static Vector<int[]> aroundChipModels_tmp;

	public const int FLAG_NARROW = 1;

	public const int FLAG_BAD_LOCATION = 2;

	public int frame_;

	public int[] visitingHumanIds_;

	public int[] equipmentSlots_;

	private int stock_;

	private int buildNo_;

	private int visitorCount_;

	public int sebFrame_;

	private int rewardGauge_;

	private Vector<int[]> rewardBuffer_;

	private int rewardFrame_;

	private int rewardNum_;

	private int rewardType_;

	public TraderData trader_;

	public Vector<int> appliedTraders_;

	public int applyFrame_;

	public int present_;

	private ItemData item_;

	private int itemTime_;

	public int buildWait_;

	public int buildMaxWait_;

	private int[] extraParams_;

	private int paramRate_;

	public MapChip mapchip_;

	public MapChip[][] mapchips_;

	public Map map_;

	public ChipModel model_;

	public Vector<int[]> affinityList_;

	public Vector<int> aroundParamUpChips_;

	private int[] equipmentParams_;

	public Vector<Building> linkBuildings_;

	public Elevator elevator_;

	private int flag_;

	private int fare_;

	private int extraAttributeValue_;

	public int eventCornerChara_;

	private Vector<int[]> paramEffectBuffer_;

	private int[] oldParams_;

	public bool visited_;

	public bool isInvalidAroundParams_;

	public int oldPlatformNo_;

	private static Vector<int> tmpVisitingHumanIndices_;

	static Building()
	{
	}

	public Building(Map map)
	{
	}

	public Building(Map map, int floor, int xi, int yi)
	{
	}

	private void Init(Map map, int floor, int xi, int yi)
	{
	}

	public int GetBuildFrame()
	{
		return 0;
	}

	public bool Update()
	{
		return false;
	}

	private void UpdateRewardGauge()
	{
	}

	public void SetModelId(int id, int frame)
	{
	}

	public void SetFrame(int frame)
	{
	}

	public void BuildEnd()
	{
	}

	public void BuildEnd(bool skip, bool replace = false)
	{
	}

	public void BuildEnd(bool skip, bool ignoreStairway, bool replace = false, bool update = true)
	{
	}

	public void DestructEnd(bool update = true, bool replace = false)
	{
	}

	public void DestructEnd(bool ignoreStairway, bool update, bool replace)
	{
	}

	public bool IsConstructing()
	{
		return false;
	}

	public int GetBuildNo()
	{
		return 0;
	}

	public int CountVisitingHumans()
	{
		return 0;
	}

	public bool IsFull(int gender = -1)
	{
		return false;
	}

	public int SeekEmptyVisitingPointId(int gender = -1)
	{
		return 0;
	}

	public Vector<int> GetVisitingHumanIndices()
	{
		return null;
	}

	public void AddStock(int num)
	{
	}

	public void FillStock()
	{
	}

	public bool IsStockEmpty()
	{
		return false;
	}

	public void SubStock(int num)
	{
	}

	public void CreateNoStockFukidashi()
	{
	}

	public int GetTradersParam(int type)
	{
		return 0;
	}

	public int GetStock()
	{
		return 0;
	}

	public int GetEquipmentMax()
	{
		return 0;
	}

	public int GetQuality(bool includeTradersParam = true)
	{
		return 0;
	}

	public int GetStockMax()
	{
		return 0;
	}

	public int GetCharge()
	{
		return 0;
	}

	public int GetRent()
	{
		return 0;
	}

	public int GetFare()
	{
		return 0;
	}

	public int GetEquipmentParam(int param)
	{
		return 0;
	}

	public int GetExtraQualityRate()
	{
		return 0;
	}

	public int GetExtraStock()
	{
		return 0;
	}

	public int GetExtraChargeRate()
	{
		return 0;
	}

	public int GetExtraFareRate()
	{
		return 0;
	}

	public int GetSeasonBonus()
	{
		return 0;
	}

	public void EquipItem(int slotIndex, int itemDataId)
	{
	}

	public void RemoveItem(int slotIndex)
	{
	}

	public int GetParam(int type)
	{
		return 0;
	}

	public void UpdateBonusParams(bool backupParams, bool showsFukidashi = true, int delay = 30)
	{
	}

	private void UpdateEquipParams()
	{
	}

	private void UpdateCombinations(bool showsFukidashi = true, int delay = 0)
	{
	}

	private void UpdateFrontObjEffect(bool showsFukidashi = true)
	{
	}

	private bool CheckFrontObjEffect()
	{
		return false;
	}

	public void UpdateLocationAffinity(bool showsFukidashi = true)
	{
	}

	public bool UpdateFare()
	{
		return false;
	}

	private static void CreateInfluenceFukidashi(int paramType, string format, int param, int delay, Building building, int offY)
	{
	}

	public Vector<int[]> GetAroundChips(int range)
	{
		return null;
	}

	private void VisitAroundMapChip(int floor, int xi, int yi, int range)
	{
	}

	public void Visit(Human human)
	{
	}

	public int GetVisitorCount()
	{
		return 0;
	}

	public void Action()
	{
	}

	public void AddRewardValue(int value)
	{
	}

	private void AddRewardGauge(int value)
	{
	}

	public int GetRewardGauge()
	{
		return 0;
	}

	public int GetRewardGaugeRate()
	{
		return 0;
	}

	public int GetRewardMax()
	{
		return 0;
	}

	public int GetRewardValue()
	{
		return 0;
	}

	public int GetRewardFrame()
	{
		return 0;
	}

	public int GetRewardType()
	{
		return 0;
	}

	public int GetRewardNum()
	{
		return 0;
	}

	public void ResetRewardNum()
	{
	}

	public void RestoreRewardType()
	{
	}

	public bool IsRent()
	{
		return false;
	}

	public bool IsWanted()
	{
		return false;
	}

	public int GetAppliedNum()
	{
		return 0;
	}

	public int GetWantedProgressRate()
	{
		return 0;
	}

	public bool AttachItem(ItemData item)
	{
		return false;
	}

	public ItemData GetAttachedItem()
	{
		return null;
	}

	public void SubAttachedItemTime(int time)
	{
	}

	public int GetAttachedItemTime()
	{
		return 0;
	}

	public int GetAttributeValue()
	{
		return 0;
	}

	public int GetMapAttributeValue()
	{
		return 0;
	}

	public void Copy(Building b)
	{
	}

	public bool Check(int bit)
	{
		return false;
	}

	public int GetEmptyEquipSlotsNum()
	{
		return 0;
	}

	public void StartWantedTrader()
	{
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
