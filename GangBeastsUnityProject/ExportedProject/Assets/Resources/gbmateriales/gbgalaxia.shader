Shader "GB/Personaje/Galaxia" {
	Properties {
		_ColorFondo ("Fondo", Vector) = (0.015,0,0.035,1)
		_ColorNebulosa ("Nebulosa", Vector) = (0.36,0.08,0.52,1)
		_ColorCalido ("Nebulosa calida", Vector) = (0.85,0.25,0.55,1)
		_ColorBorde ("Borde", Vector) = (0.62,0.32,1,1)
		_Escala ("Escala del cielo", Range(0.5, 6)) = 2.2
		_Estrellas ("Densidad de estrellas", Range(10, 120)) = 55
		_Brillo ("Brillo de estrellas", Range(0, 4)) = 2.2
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