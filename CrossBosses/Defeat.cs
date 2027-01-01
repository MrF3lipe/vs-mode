using System;
using System.Collections;
using GlobalEnums;
using UnityEngine;

namespace CrossBosses;

internal static class Defeat
{
	public static bool Rematch;

	public const float Wait = 10f;

	private static float nextLog;

	public static bool Now { get; private set; }

	public static bool Down { get; private set; }

	public static bool Told { get; private set; }

	public static bool Ending { get; private set; }

	public static int Pick { get; private set; }

	public static bool Asks
	{
		get
		{
			if (Told && !Ending)
			{
				return Versus.On;
			}
			return false;
		}
	}

	public static float Left { get; private set; }

	private static GameObject Hero => HeroController.instance.gameObject;

	private static GameObject Doll
	{
		get
		{
			if (KnightMod.Active)
			{
				GameObject hero = KnightMod.Hero;
				if ((object)hero != null && (bool)hero)
				{
					return hero;
				}
			}
			return Hero;
		}
	}

	private static Rigidbody2D Body => Doll.GetComponent<Rigidbody2D>();

	private static tk2dSpriteAnimator? Look => Doll.GetComponent<tk2dSpriteAnimator>();

	private static bool Right
	{
		get
		{
			if (!KnightMod.Active)
			{
				return HeroController.instance.cState.facingRight;
			}
			return KnightMod.FacingRight;
		}
	}

	private static Vector2 Feet
	{
		get
		{
			Collider2D component = Doll.GetComponent<Collider2D>();
			if (!component)
			{
				return Doll.transform.position;
			}
			return new Vector2(component.bounds.center.x, component.bounds.min.y);
		}
	}

	public static void Forget()
	{
		Now = (Down = (Told = (Ending = (Rematch = false))));
	}

	public static IEnumerator Fall(string who)
	{
		Game game = Game.Instance;
		if (Now || game.Leaving)
		{
			yield break;
		}
		Forget();
		Now = true;
		Pick = 0;
		Left = 10f;
		game.HealOnReturn = true;
		GameManager gm = GameManager.instance;
		PlayerData pd = PlayerData.instance;
		bool pause = pd.disablePause;
		bool bag = pd.disableInventory;
		bool disablePause = true;
		pd.disableInventory = true;
		pd.disablePause = disablePause;
		Try("fall", () =>
		{
			if (KnightMod.Active)
			{
				KnightMod.Fall(down: true);
			}
			else
			{
				HeroController instance = HeroController.instance;
				EventRegister.SendEvent(EventRegisterEvents.FsmCancel);
				instance.CancelDamageRecoil();
				instance.RelinquishControl();
				instance.StopAnimationControl();
				instance.AffectedByGravity(gravityApplies: true);
			}
			Rigidbody2D body = Body;
			body.bodyType = RigidbodyType2D.Dynamic;
			body.linearVelocity = new Vector2(Right ? (-8) : 8, 14f);
		});
		Try("slow motion", () =>
		{
			gm.StartCoroutine(gm.FreezeMoment(0f, 0.4f, 1f, 0.06f));
		});
		Try("shaking", () =>
		{
			GameCameras.instance.cameraShakeFSM.SendEvent("BigShake");
		});
		Try("music", game.Music.Silence);
		float began = Time.unscaledTime;
		float told = 0f;
		float start = Body.position.y;
		bool bottomless = false;
		while (!game.Leaving && !gm.IsInSceneTransition)
		{
			float num = Time.unscaledTime - began;
			Try("lying down", () =>
			{
				Rigidbody2D body = Body;
				RaycastHit2D raycastHit2D = Physics2D.Raycast(Feet + Vector2.up * 0.3f, Vector2.down, 40f, 256);
				if (!Down && body.linearVelocity.y <= 0.1f && (bool)raycastHit2D && raycastHit2D.distance < 0.42f)
				{
					Down = true;
					if (!Shell.Worn)
					{
						Hero.GetComponent<HeroAudioController>().PlaySound(HeroSounds.HARD_LANDING);
					}
					GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
				}
				if (Down)
				{
					body.linearVelocity = new Vector2(Mathf.MoveTowards(body.linearVelocity.x, 0f, 40f * Time.deltaTime), body.linearVelocity.y);
				}
				else if (!raycastHit2D && body.position.y < start - 6f && !bottomless)
				{
					bottomless = true;
				}
				if (bottomless)
				{
					body.linearVelocity = Vector2.zero;
				}
				if (!Shell.Worn)
				{
					tk2dSpriteAnimator look = Look;
					if ((object)look != null && (bool)look)
					{
						string text = (Down ? "Prostrate" : (KnightMod.Active ? "Stun" : "Death"));
						if (look.CurrentClip?.name != text)
						{
							look.Play(text);
						}
					}
				}
			});
			if (!Told && num > 1.2f)
			{
				Told = true;
				told = Time.unscaledTime;
				game.Match.Over(Stage.Verdict.Lost);
			}
			if (Told)
			{
				float num2 = Time.unscaledTime - told;
				Left = 10f - num2;
				if (!Asks)
				{
					if (num2 > 2.2f)
					{
						break;
					}
				}
				else
				{
					Pad.Look(num2 < 0.7f);
					if (num2 > 0.7f)
					{
						if (Pad.X != 0)
						{
							Pick = 1 - Pick;
							Paint.SoundMove();
						}
						if (Pad.Yes)
						{
							Rematch = Pick == 0;
							Paint.SoundYes();
							break;
						}
						if (Pad.No)
						{
							Paint.SoundNo();
							break;
						}
					}
					if (Left <= 0f)
					{
						break;
					}
				}
			}
			yield return null;
		}
		Ending = true;
		for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime)
		{
			if (game.Leaving)
			{
				break;
			}
			yield return null;
		}
		Try("getting up", () =>
		{
			Body.linearVelocity = Vector2.zero;
			if (KnightMod.Active)
			{
				KnightMod.Fall(down: false);
			}
			else
			{
				HeroController instance = HeroController.instance;
				instance.RegainControl();
				instance.StartAnimationControl();
			}
		});
		pd.disablePause = pause;
		pd.disableInventory = bag;
		Now = false;
		while (Game.InArena && !game.Leaving)
		{
			game.ReturnHome(who + " was defeated", Stage.Verdict.Lost);
			yield return null;
		}
		Down = false;
		Ending = false;
		Told = false;
	}

	private static void Try(string what, Action step)
	{
		try
		{
			step();
		}
		catch (Exception arg)
		{
			if (!(Time.unscaledTime < nextLog))
			{
				nextLog = Time.unscaledTime + 1f;
				Game.Log.LogError($"Defeat, {what}: {arg}");
			}
		}
	}
}
