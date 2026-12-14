using java.util;
using main;

namespace game;

public class EffectManager
{
	private const int EFFECT_MAX = 256;

	private static EffectManager instance_;

	private static AppData apdat_;

	private Vector<Effect> effects_;

	private Effect[] visibleEffects_;

	static EffectManager()
	{
	}

	private EffectManager()
	{
	}

	public static EffectManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void Add(int res, int sebId, int floor, int x, int y, int depth, int delay = 0)
	{
	}

	public void Update()
	{
	}

	public void Draw(int offX, int offY)
	{
	}

	private int VisibleCheck(int offX, int offY)
	{
		return 0;
	}
}
