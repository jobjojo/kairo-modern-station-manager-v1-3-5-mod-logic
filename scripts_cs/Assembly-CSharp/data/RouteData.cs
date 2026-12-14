using System;
using ext.util;
using game;
using java.io;

namespace data;

public class RouteData : BaseData
{
	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_METRO = 2;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int ADD_ATTRIBUTE_YEARS = 5;

	public const int ADD_ATTRIBUTE_MONTH = 60;

	public string name_;

	[Obsolete]
	public int appearanceOrder_;

	public long cost_;

	public int population_;

	public int perfectBuildNum_;

	public int perfectQualityAve_;

	public int rank_;

	public int intervalFrame_;

	public int initialFare_;

	public int fareMax_;

	public int firstTrainHour_;

	public int lastTrainHour_;

	private int[][] customerRates_;

	public int[] attributes_;

	public int[] foundRoutePoints_;

	public int state_;

	public int trainSetCount_;

	private int periodMonth_;

	private int totalPeriodMonth_;

	private int[][] customerRatesHalf_;

	private int[] fareRange_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetFareMin()
	{
		return 0;
	}

	public int GetFareMax()
	{
		return 0;
	}

	public int[] UpdateFareRange(Map map)
	{
		return null;
	}

	public static int GetFare(int farePoint)
	{
		return 0;
	}

	public void AddPeriodMonth(int month)
	{
	}

	public void ResetPeriodMonth()
	{
	}

	public int GetPeriodMonth()
	{
		return 0;
	}

	public int GetTotalPeriodMonth()
	{
		return 0;
	}

	public int GetAttributeValue(int attribute)
	{
		return 0;
	}

	public int[][] GetCustomerRates(int groundUnderAffinity)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
