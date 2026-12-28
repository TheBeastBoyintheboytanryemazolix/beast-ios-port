Shader "GB/Personaje/Slime" {
	Properties {
		_BaseColor ("Color", Vector) = (0.28,0.95,0.3,0.42)
		_ColorProfundo ("Color profundo", Vector) = (0.05,0.45,0.12,1)
		_RimColor ("Borde", Vector) = (0.75,1,0.6,1)
		_Temblor ("Temblor", Range(0, 0.03)) = 0.008
		_Brillo ("Brillo humedo", Range(0, 4)) = 1.8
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