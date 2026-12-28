Shader "GB/Personaje/Diamante" {
	Properties {
		_BaseColor ("Color", Vector) = (0.72,0.9,1,0.32)
		_RimColor ("Color del borde", Vector) = (0.92,0.98,1,1)
		_RimPower ("Fuerza del borde", Range(0.5, 8)) = 2.2
		_Facetas ("Facetas", Range(0, 1)) = 0.65
		_Destello ("Destello", Range(0, 4)) = 1.6
		_Reflejo ("Reflejo del entorno", Range(0, 2)) = 0.8
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
}