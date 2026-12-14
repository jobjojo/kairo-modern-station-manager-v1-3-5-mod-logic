using kairo.unity.ui;
using main;

namespace game;

public class ParticleSystem
{
	private const int PARTICLE_MAX = 128;

	private static ParticleSystem instance_;

	private static AppData apdat_;

	private int numActive_;

	private Particle[] particles_;

	private Particle[] visibleParticles_;

	static ParticleSystem()
	{
	}

	private ParticleSystem()
	{
	}

	public static ParticleSystem GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void CreateParticle(int res, int sebId, int x, int y, int vx, int vy, int rotation = 0, int rotationSpeed = 0)
	{
	}

	private void ActivateParticle(int index)
	{
	}

	private void DeactiveParticle(int index)
	{
	}

	public void Update()
	{
	}

	public void Draw(Graphics g)
	{
	}

	private int VisibleCheck()
	{
		return 0;
	}
}
