sampler2D uImage0 : register(s0);
sampler2D uImage1 : register(s1);
float4 cloudCol1 = float4(246.0 / 255.0, 163.0 / 255.0, 239.0 / 255.0, 1);
float4 cloudCol2 = float4(205.0 / 255.0, 203.0 / 255.0, 223.0 / 255.0, 1);
float4 cloudCol3 = float4(49.0 / 255.0, 51.0 / 255.0, 97.0 / 255.0, 1) * 5;
float speed = 0.01;
float intensity = 1;
float alpha = 1;
float uTime;

float4 PixelShaderFunction(float2 uv : TEXCOORD0) : COLOR0
{
    float4 offsetMask = tex2D(uImage1, uv + float2(uTime * speed * 2, uTime * speed * -0.05)) * 0.5
    + tex2D(uImage1, uv + float2(uTime * speed * 4.15, uTime * speed * -0.025)) * 0.5;
    
    float offset = pow(offsetMask, 2) * 0.2 + 0.5;
    float4 c2 = clamp(pow(tex2D(uImage1, 3 * uv * offset + float2(uTime * speed * 0.5, 0)), 2) * 1.3, 0, 1);
    float4 c3 = clamp(pow(tex2D(uImage1, 1.5 * uv * offset + float2(uTime * speed * 2, 0) + float(0.5)), 2) * 1.3, 0, 1);
    
    float sinY = sin((1 - uv.y) * 3.14);
    float4 cloudy1 = c2 * intensity * lerp(cloudCol1, cloudCol2, clamp(sinY * c2 * 2, 0, 1) * c2) * 0.9;
    float4 cloudy2 = c3 * (intensity * 1.25) * lerp(cloudCol1, cloudCol3, clamp(sinY * c2 * 2, 0, 1) * c2);

    float4 cloudFinal = pow(cloudy1 + cloudy2, 3) * 0.6;
    return saturate(lerp(lerp(cloudCol2, cloudCol3, 0.5), cloudCol1 , 1-uv.y) * 0.1 + cloudFinal) * pow(1-uv.y, 2) * 2 * alpha;
}


technique Technique1
{
    pass hikSky
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
   
}