using System;
using System.Collections;
using UnityEngine;

namespace UmbraEvolution
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	public class PerLayerCulling : MonoBehaviour
    {
        //Unity引擎的相机每层裁剪距离控制脚本，主要功能是为不同的图层(Layer)设置不同的裁剪距离，以优化渲染性能。
		[Serializable]
		public class LayerCullInfo
		{
			[ReadOnlyInInspector]
			public string layerName;

			[GreaterThanFloat(0f, false)]
			public float cullDistance;

			public bool showGizmo;

			public Color gizmoColor = Color.cyan;
		}

		[Tooltip("Set this as the default distance you want culling to occur across the majority of layers.")]
		[GreaterThanFloat(0f, false)]
		public float defaultCullDistance;

		[Tooltip("A multiplier applied to all distances you've entered for an easy way to modify performance dynamically")]
		[GreaterThanFloat(0f, false)]
		public float distanceMultiplier = 1f;

		private float oldDefaultCullDistance;

		[Tooltip("In order to work properly, this must always have 32 elements, each corrisponding to the index of your layers. Set each index to set culling distance of a layer. For example: set Element 0 to 1000 and all objects on the default layer will cull at 1000 units from this camera. The layer names should automatically be appropriately assigned for you though, so you don't have to look them up.")]
		public LayerCullInfo[] layerCullInfos = new LayerCullInfo[32];

		public const int NUMBER_OF_UNITY_LAYERS = 32;

		private Camera myCamera;

		public CustomCulling low;

		public CustomCulling medium;

		public CustomCulling high;

		private void Awake()
		{
			myCamera = GetComponent<Camera>();
			if (Application.isPlaying || !Application.isEditor)
			{
				return;
			}
			if (distanceMultiplier > 0f)
			{
				defaultCullDistance = myCamera.farClipPlane / distanceMultiplier;
			}
			else
			{
				Debug.LogError("Distance multiplier is less than or equal to 0.");
			}
			oldDefaultCullDistance = defaultCullDistance;
			for (int i = 0; i < 32; i++)
			{
				if (layerCullInfos[i] == null)
				{
					layerCullInfos[i] = new LayerCullInfo();
					layerCullInfos[i].cullDistance = defaultCullDistance;
				}
				if (LayerMask.LayerToName(i) != string.Empty)
				{
					layerCullInfos[i].layerName = LayerMask.LayerToName(i);
				}
				else
				{
					layerCullInfos[i].layerName = "Layer Not Defined";
				}
			}
		}

		private void Start()
		{
			if (Application.isPlaying)
			{
				StartCoroutine(AssignUpdatedValues());
			}
			SetMyDistances();
		}

		private void SetMyDistances()
		{
			CustomCulling customCulling = null;
			if (ProgressManager.Instance.qualityLevel == 1)
			{
				customCulling = low;
			}
			else if (ProgressManager.Instance.qualityLevel == 2)
			{
				customCulling = medium;
			}
			else if (ProgressManager.Instance.qualityLevel == 3)
			{
				customCulling = high;
			}
			defaultCullDistance = customCulling.all;
			layerCullInfos[14].cullDistance = customCulling.lowest;
			layerCullInfos[15].cullDistance = customCulling.medium;
			layerCullInfos[16].cullDistance = customCulling.high;
		}

		private void OnValidate()
		{
			if (!myCamera)
			{
				myCamera = GetComponent<Camera>();
			}
			if (layerCullInfos.Length != 32)
			{
				LayerCullInfo[] array = new LayerCullInfo[32];
				for (int i = 0; i < layerCullInfos.Length; i++)
				{
					array[i].cullDistance = layerCullInfos[i].cullDistance;
				}
				for (int j = layerCullInfos.Length; j < 32; j++)
				{
					array[j].cullDistance = defaultCullDistance;
				}
				layerCullInfos = array;
			}
			if (defaultCullDistance < myCamera.nearClipPlane)
			{
				defaultCullDistance = myCamera.nearClipPlane + 0.01f;
			}
			LayerCullInfo[] array2 = layerCullInfos;
			foreach (LayerCullInfo layerCullInfo in array2)
			{
				if (layerCullInfo.cullDistance < myCamera.nearClipPlane)
				{
					layerCullInfo.cullDistance = myCamera.nearClipPlane + 0.01f;
				}
			}
			float cullDistance = layerCullInfos[0].cullDistance;
			LayerCullInfo[] array3 = layerCullInfos;
			foreach (LayerCullInfo layerCullInfo2 in array3)
			{
				if (layerCullInfo2.cullDistance < cullDistance)
				{
					cullDistance = layerCullInfo2.cullDistance;
				}
			}
			if (cullDistance * distanceMultiplier < myCamera.nearClipPlane + 0.01f)
			{
				distanceMultiplier = (myCamera.nearClipPlane + 0.01f) / cullDistance;
			}
			LayerCullInfo[] array4 = layerCullInfos;
			foreach (LayerCullInfo layerCullInfo3 in array4)
			{
				if (layerCullInfo3.cullDistance == oldDefaultCullDistance)
				{
					layerCullInfo3.cullDistance = defaultCullDistance;
				}
			}
			float cullDistance2 = layerCullInfos[0].cullDistance;
			LayerCullInfo[] array5 = layerCullInfos;
			foreach (LayerCullInfo layerCullInfo4 in array5)
			{
				if (layerCullInfo4.cullDistance > cullDistance2)
				{
					cullDistance2 = layerCullInfo4.cullDistance;
				}
			}
			myCamera.farClipPlane = cullDistance2 * distanceMultiplier;
			oldDefaultCullDistance = defaultCullDistance;
		}

		public void ResetDefaults()
		{
			LayerCullInfo[] array = layerCullInfos;
			foreach (LayerCullInfo layerCullInfo in array)
			{
				layerCullInfo.cullDistance = defaultCullDistance;
			}
		}

		private IEnumerator AssignUpdatedValues()
		{
			while (true)
			{
				OnValidate();
				float[] cullFloatArray = new float[32];
				for (int i = 0; i < 32; i++)
				{
					cullFloatArray[i] = layerCullInfos[i].cullDistance * distanceMultiplier;
				}
				myCamera.layerCullDistances = cullFloatArray;
				yield return new WaitForSeconds(1f);
			}
		}

		private void OnDrawGizmosSelected()
		{
			LayerCullInfo[] array = layerCullInfos;
			foreach (LayerCullInfo layerCullInfo in array)
			{
				if (layerCullInfo.showGizmo)
				{
					Gizmos.matrix = base.transform.localToWorldMatrix;
					Gizmos.color = layerCullInfo.gizmoColor;
					Gizmos.DrawFrustum(base.transform.position, myCamera.fieldOfView, layerCullInfo.cullDistance * distanceMultiplier, myCamera.nearClipPlane, myCamera.aspect);
				}
			}
		}
	}
}
