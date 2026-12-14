using ext.util;
using java.io;

namespace data;

public class MapData : BaseData
{
	public const int FLAG_SNOW = 1;

	public const int FLAG_INIT_FIND = 2;

	public const int FLOOR_MIN = -2;

	public const int NAME_CHARAS = 10;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int RANKING_BONUS_CARS_NUM = 3;

	public string name_;

	public string stationName_;

	public int mapId_;

	public int[] entrances_;

	public int[] backgrounds_;

	public int imgId_;

	public int bottomFloor_;

	public int topFloor_;

	public int population_;

	public int restartCostBilling_;

	public int restartCostCoin_;

	public int addAreaCostMin_;

	public int addAreaCostMax_;

	public int addAreaCostUpStep_;

	public int addAreaCostSkipCoinCost_;

	public int expandCostMin_;

	public int expandCostMax_;

	public int expandCostUpStep_;

	public int expandCostSkipCoinCost_;

	public int addFloorCost_;

	public int addFloorUpCost_;

	public int pinchScaleMin_;

	public int rankingDifficulty_;

	public int rankingBonusCar_;

	public int carNumMax_;

	public int[] attributes_;

	public int[] mapTexts_;

	public bool rankingBonusGotten_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public bool IsOpen()
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
