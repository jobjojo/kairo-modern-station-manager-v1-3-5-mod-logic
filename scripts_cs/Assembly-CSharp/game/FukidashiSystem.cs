using kairo.unity.ui;
using main;

namespace game;

public class FukidashiSystem
{
	private static FukidashiSystem instance_;

	private const int MAX_FUKIDASHIS = 256;

	private const int FUKIDASHI_BACK_WIDTH = 72;

	private const int FUKIDASHI_BACK_HEIGHT = 21;

	private const int FRAME_MAX = 20;

	private static AppData apdat_;

	private int numActive_;

	private Fukidashi[] fukidashis_;

	private Fukidashi[] visibleFukidashis_;

	static FukidashiSystem()
	{
	}

	private FukidashiSystem()
	{
	}

	public static FukidashiSystem GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public int CreateFukidashi(int imageId, object args, int frameMax = 20, int delay = 0)
	{
		return 0;
	}

	public Fukidashi CreateFukidashi(int res, int seb, object args, int sebFrame = -1, int offX = 0, int offY = 0, Fukidashi parent = null, int delay = 0, int frameMax = 0)
	{
		return null;
	}

	public void CreateNumFukidashi(int res, int seb, object args, string value, int anchor, int offX = 0, int offY = 0, Fukidashi parent = null, int delay = 0, int frameMax = 0)
	{
	}

	private ResourceManager GetResourceManager(int res)
	{
		return null;
	}

	private void ActivateFukidashi(int index)
	{
	}

	private void DeactiveFukidashi(int index)
	{
	}

	public void Update()
	{
	}

	private void UpdateFukidashi(Fukidashi fukidashi)
	{
	}

	public void Draw(int offX, int offY)
	{
	}
}
