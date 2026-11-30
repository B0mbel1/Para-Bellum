Shader "Custom/TacticalGlobe"
{
    Properties
    {
        _MainTex ("Visual Map (Globe_Base)", 2D) = "black" {}
        _IDTex ("Map ID (Globe_ID)", 2D) = "black" {}
        _HoverColor ("ID Color under the Cursor", Color) = (0,0,0,1)
        _SelectedColor ("ID Color of Chosen Country", Color) = (0,0,0,1)
        _GlowColor ("Glow Color", Color) = (1.0, 0.45, 0.05, 1.0)
        _BorderWidth ("Glow thickness", Range(0.0005, 0.01)) = 0.002
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            sampler2D _IDTex;
            float4 _HoverColor;
            float4 _SelectedColor;
            float4 _GlowColor;
            float _BorderWidth;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            bool IsMatch(float3 c1, float3 c2)
            {
                return distance(c1, c2) < 0.015;            
            }

            float GetCountryHighlight(float2 uv, float3 targetID)
            {
                if (targetID.r + targetID.g + targetID.b < 0.015) return 0.0;

                float3 center = tex2D(_IDTex, uv).rgb;
                if (!IsMatch(center, targetID)) return 0.0;

                float3 n1 = tex2D(_IDTex, uv + float2(_BorderWidth, 0)).rgb;
                float3 n2 = tex2D(_IDTex, uv + float2(-_BorderWidth, 0)).rgb;
                float3 n3 = tex2D(_IDTex, uv + float2(0, _BorderWidth)).rgb;
                float3 n4 = tex2D(_IDTex, uv + float2(0, -_BorderWidth)).rgb;

                bool isEdge = !IsMatch(n1, targetID) || !IsMatch(n2, targetID) ||
                              !IsMatch(n3, targetID) || !IsMatch(n4, targetID);

                return isEdge ? 1.0 : 0.18;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed4 baseCol = fixed4(tex.rgb * tex.a, 1.0);
                
                float hoverMask = GetCountryHighlight(i.uv, _HoverColor.rgb) * 0.6;
                float selectMask = GetCountryHighlight(i.uv, _SelectedColor.rgb);

                float totalMask = max(hoverMask, selectMask);
                return lerp(baseCol, _GlowColor, saturate(totalMask));
            }
            ENDCG
        }
    }
}