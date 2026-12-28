Shader "GB/Personaje/Dibujo" {
	Properties {
		_ColorLuz ("Luz", Vector) = (0.98,0.2,0.52,1)
		_ColorMedio ("Medio", Vector) = (0.62,0.12,0.62,1)
		_ColorSombra ("Sombra", Vector) = (0.13,0.07,0.38,1)
		_ColorTrama ("Puntos y rayas", Vector) = (0.05,0.02,0.12,1)
		_ColorBorde ("Borde", Vector) = (1,0.9,0.12,1)
		_ColorPintura1 ("Pintura 1", Vector) = (0.25,1,0.35,1)
		_ColorPintura2 ("Pintura 2", Vector) = (0.1,0.85,1,1)
		_Puntos ("Densidad de puntos", Range(20, 200)) = 90
		_Contorno ("Grosor del contorno", Range(0, 0.03)) = 0.011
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