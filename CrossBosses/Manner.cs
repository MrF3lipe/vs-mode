using System;
using System.Collections;

namespace CrossBosses;

internal sealed class Manner
{
	public float Apart = 4f;

	public float Rest = 1.2f;

	public float Longest = 1.9f;

	public float Bold = 0.5f;

	public Func<IEnumerator>? Enter;

	public float Aside = 4.5f;

	public string Hop = "Evade";

	public string Vault = "";

	public string Out = "";

	public string In = "";

	public string Gone = "";

	public string Came = "";

	public Action? Flare;

	public Func<IEnumerator>? Leave;
}
