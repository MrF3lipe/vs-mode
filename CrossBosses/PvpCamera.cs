using UnityEngine;

namespace CrossBosses;

internal static class PvpCamera
{
	private static bool active;
	private static float baseOrthoSize;
	private static float baseFov;
	private static bool savedBase;

	public static void LateUpdate(Transform? p1, Transform? p2, ArenaSpace space)
	{
		if (!PvpConfig.SharedCamera.Value || !p1 || !p2 || !GameCameras.instance)
		{
			Restore();
			return;
		}

		CameraTarget ct = GameCameras.instance.cameraTarget;
		Camera cam = GameCameras.instance.mainCamera;
		if (!ct || !cam)
		{
			return;
		}

		if (!savedBase)
		{
			baseOrthoSize = cam.orthographicSize;
			baseFov = cam.fieldOfView;
			savedBase = true;
		}

		active = true;
		ct.detachedFromHero = true;

		Vector3 mid = (p1.position + p2.position) * 0.5f;
		mid.y += 1.2f;
		if (space.Right > space.Left)
		{
			mid.x = Mathf.Clamp(mid.x, space.Left + 4f, space.Right - 4f);
		}
		mid.z = ct.transform.position.z;
		ct.transform.position = Vector3.Lerp(ct.transform.position, mid, Time.unscaledDeltaTime * 7f);

		float dist = Vector2.Distance(p1.position, p2.position);
		float maxZoom = Mathf.Clamp(PvpConfig.CameraMaxZoom.Value, 1f, 2f);
		float t = Mathf.InverseLerp(10f, 26f, dist);
		float mult = Mathf.Lerp(1f, maxZoom, t);

		if (cam.orthographic)
		{
			cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, baseOrthoSize * mult, Time.unscaledDeltaTime * 5f);
		}
		else
		{
			cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, baseFov * mult, Time.unscaledDeltaTime * 5f);
		}
	}

	public static void Restore()
	{
		if (!active)
		{
			return;
		}
		active = false;
		if (GameCameras.instance)
		{
			CameraTarget ct = GameCameras.instance.cameraTarget;
			if (ct)
			{
				ct.detachedFromHero = false;
			}
			Camera cam = GameCameras.instance.mainCamera;
			if (cam && savedBase)
			{
				if (cam.orthographic) cam.orthographicSize = baseOrthoSize;
				else cam.fieldOfView = baseFov;
			}
		}
		savedBase = false;
	}
}
