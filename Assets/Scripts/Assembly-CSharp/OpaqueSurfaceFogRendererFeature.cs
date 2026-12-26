using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class OpaqueSurfaceFogRendererFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct OpaqueSurfaceFogSettings
	{
		[ColorUsage(false, true)]
		public Color skyColor;

		[ColorUsage(false, true)]
		public Color fogColor;

		[Range(0f, 1f)]
		public float fogLightScatterIntensity;

		[Min(0.001f)]
		public float skyFogMaxDepth;

		[Min(0.001f)]
		public float skyFogElevation;

		[Min(0.001f)]
		public float groundFogMaxDepth;

		public float groundFogElevation;
	}

	private class OpaqueSurfaceFogRenderPass : ScriptableRenderPass
	{
		private class FogPassData
		{
			public TextureHandle depth;

			public Material material;
		}

		private readonly string profilerTag;

		private Material blitMaterial;

		private readonly int idViewDirBL;

		private readonly int idViewDirBR;

		private readonly int idViewDirTL;

		private readonly int idViewDirTR;

		private RTHandle Source { get; set; }

		public OpaqueSurfaceFogRenderPass(string profilerTag)
		{
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
		}

		public void Setup(RTHandle source)
		{
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}

		public void InitializeBlitMaterial(Shader blitShader)
		{
		}

		private void UpdateGlobalShaderProperties(CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		private Vector3 GetWorldViewDirection(float horizontalClipPos, float verticalClipPos, Matrix4x4 inverseVPMatrix, Vector3 cameraWorldPosition, float cameraFarPlaneDistance)
		{
			return default;
		}
	}

	private const string ShaderName = "Hidden/GangBeasts/OpaqueSurfaceFog";

	[SerializeField]
	private OpaqueSurfaceFogSettings opaqueFogSettings;

	[SerializeField]
	private Shader opaqueFogShader;

	private OpaqueSurfaceFogRenderPass renderPass;

	public static bool Enabled;

	private static int activeSceneSettings;

	public void UpdateSettings(OpaqueSurfaceFogSettings settings)
	{
	}

	public override void Create()
	{
	}

	public static void RegisterSceneSettings(OpaqueSurfaceFogSettings settings)
	{
	}

	public static void UnregisterSceneSettings()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}

	private void InitializeRenderPassBlitMaterial()
	{
	}

	private void OnValidate()
	{
	}

	private void UpdateGlobalShaderProperties()
	{
	}

	public static void ApplyGlobals(OpaqueSurfaceFogSettings settings)
	{
	}
}
