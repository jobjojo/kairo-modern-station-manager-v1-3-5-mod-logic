using System;
using data;
using java.lang;
using java.util;
using kairo.unity.ad;
using kairo.unity.ui;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_FINISH = 4;

	private static readonly int[][] SOFT_LABELS;

	private const int RESLOAD_IMG_BRIDGE = 1;

	private const int RESLOAD_SEB_BG = 0;

	private const int RESLOAD_SEB_BRIDGE = 1;

	private const int RESLOAD_SEB_GAUGE = 2;

	private const int RESLOAD_SEB_RUNNING_KAIRO_KUN = 3;

	private const int RESLOAD_SEB_STR = 4;

	private const int RESLOAD_SEB_TRAIN = 5;

	private const int RESLOAD_SEB_FALLING_KAIRO_KUN = 6;

	private const int RESLOAD_SEB_WAIRO_KUN = 7;

	private const int RESLOAD_SEB_KAPPA = 8;

	private const int RESLOAD_SEB_KUMAX = 9;

	private const int WAIT = 4;

	private int state_;

	private int frame_;

	private int loop_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private byte[] regist_;

	private string error_;

	private int wait_;

	private long oldUpdateTime_;

	private int scrollFrame_;

	private int trainX_;

	private int kairoX_;

	private int wairoX_;

	private int kappaX_;

	private int kumaxX_;

	private JThread th_;

	private Exception e_;

	private ResourceManager resLoad_;

	private Image bgOffscreen_;

	private Vector<string[]> loadElapsedTimeStrs_;

	private InterstitialAd interstitial_;

	private static BaseData[] samples_;

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void SetupBgOffscreen()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public bool _update()
	{
		return false;
	}

	public void SmartBeginPaint(Graphics g)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void Load()
	{
	}

	private static BaseData CreateInstance(BaseData type)
	{
		return null;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private bool LoadSystem()
	{
		return false;
	}

	private void InitApp()
	{
	}

	private void UpdateRecordStore()
	{
	}

	public void Run()
	{
	}

	private void RecordLoadTime(int res, long startTimeMs)
	{
	}

	private void DrawLoadTime(Graphics g)
	{
	}
}
