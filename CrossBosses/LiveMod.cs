using UnityEngine;

namespace CrossBosses;

public abstract class LiveMod : MonoBehaviour
{
	public abstract bool Busy { get; }

	public abstract void Setup();
}
