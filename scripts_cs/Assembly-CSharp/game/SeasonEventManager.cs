using data;
using java.io;
using java.util;
using main;

namespace game;

public class SeasonEventManager
{
	private const int STATE_RESERVED = 0;

	private const int STATE_WAITING_TRAIN = 1;

	private static SeasonEventManager instance_;

	private static AppData apdat_;

	private Vector<int[]> seasonEvents_;

	static SeasonEventManager()
	{
	}

	private SeasonEventManager()
	{
	}

	public static SeasonEventManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public int GetCost(SeasonEventData se)
	{
		return 0;
	}

	public int GetNum(SeasonEventData se)
	{
		return 0;
	}

	public int GetBasisAttributeValue(SeasonEventData se)
	{
		return 0;
	}

	private int TownLevelEasing(int min, int max)
	{
		return 0;
	}

	public void ReserveSeasonEvent(int seasonEventId)
	{
	}

	public void OnTrainAppeared(Train train)
	{
	}

	public void OnTrainStopped(Train train)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
