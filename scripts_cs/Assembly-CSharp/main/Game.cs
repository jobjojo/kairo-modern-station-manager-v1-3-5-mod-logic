using data;
using game;
using java.io;
using kairo.unity.ui;

namespace main;

public class Game
{
	private static AppData apdat_;

	private const int FEVER_GAUGE_INITIAL_MAX = 200;

	private const int FEVER_GAUGE_MAX_ADD_VALUE = 50;

	private const int FEVER_GAUGE_STEP_SLIDE_IN = 0;

	private const int FEVER_GAUGE_STEP_ADD_VALUE = 1;

	private const int FEVER_GAUGE_STEP_SLIDE_OUT = 2;

	private const int FEVER_GAUGE_SLIDE_FRAME_LENGTH = 10;

	private const int FEVER_FRAME_LENGTH = 1000;

	public const int COST_BUILD = 0;

	public const int COST_ITEM = 1;

	public const int COST_TRAIN = 2;

	public const int COST_COIN = 3;

	public const int COST_EXPAND = 4;

	public const int COST_ADD_AREA = 5;

	public const int COST_ADD_FLOOR = 6;

	public const int COST_END = 7;

	public static readonly string[] COST_NAMES;

	public static readonly int[] SALE_SEASON_COST_TYPES;

	public const int PROFITS_SHARE_RATE = 40;

	public int[] costRates_;

	private Gauge feverGauge_;

	private int feverGaugeFrame_;

	private int feverGaugeStep_;

	private int feverFrame_;

	private int loopCounter_;

	public bool rush_;

	public bool seasonEventSpecialChara_;

	public bool seasonEventNumMax_;

	static Game()
	{
	}

	private void Init()
	{
	}

	public void InitCostRates()
	{
	}

	public void Update()
	{
	}

	public int GetAddFeverValue(ChipModel model)
	{
		return 0;
	}

	public void AddFeverGauge(int value)
	{
	}

	public void AddFeverGauge(ChipModel model)
	{
	}

	public void AddFeverGaugeByPercentage(int percent)
	{
	}

	public void UpdateFeverGauge()
	{
	}

	public int GetFeverGaugeFrame()
	{
		return 0;
	}

	public int GetFeverGaugeCurrentAddValue()
	{
		return 0;
	}

	public int GetFeverGaugeRate()
	{
		return 0;
	}

	public bool IsFeverGaugeFull()
	{
		return false;
	}

	public bool WillFeverGaugeFull()
	{
		return false;
	}

	public bool IsFeverTimeZone()
	{
		return false;
	}

	public void Fever()
	{
	}

	public void UpdateFever()
	{
	}

	public bool IsFever()
	{
		return false;
	}

	public void DrawFeverGauge(Graphics g, int x, int y)
	{
	}

	public void DrawFeverButton(Graphics g, int x, int y)
	{
	}

	public void DrawFeverMeter(Graphics g, int x, int y)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void SerializeShare(OutputStream stream)
	{
	}

	public void DeserializeShare(InputStream stream)
	{
	}
}
