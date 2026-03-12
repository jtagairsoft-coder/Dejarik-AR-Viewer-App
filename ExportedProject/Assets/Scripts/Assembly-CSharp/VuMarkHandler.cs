using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class VuMarkHandler : MonoBehaviour
{
	public AugmentationObject[] AugmentationObjects;

	private GameObject exstingVuMark;

	private static Dictionary<string, Texture2D> sVuMarkInstanceTextures;

	private Dictionary<string, GameObject> mVuMarkAugmentationObjects;

	private void Start()
	{
	}

	public void OnVuMarkFound(VuMarkBehaviour vuMarkBehaviour)
	{
	}

	public void OnVuMarkLost(VuMarkBehaviour vuMarkBehaviour)
	{
	}

	private GameObject GetVuMarkAugmentation(string vuMarkId)
	{
		return null;
	}

	private void DestroyChildAugmentations(VuMarkBehaviour vuMarkBehaviour)
	{
	}
}
