sampler uImage0 : register(s0); // The contents of the screen.
sampler uImage1 : register(s1); // Up to three extra textures you can use for various purposes (for instance as an overlay).
sampler uImage2 : register(s2);
sampler uImage3 : register(s3);
float3 uColor;
float3 uSecondaryColor;
float2 uScreenResolution;
float2 uScreenPosition; // The position of the camera.
float2 uTargetPosition; // The "target" of the shader, what this actually means tends to vary per shader.
float2 uDirection;
float uOpacity;
float uTime;
float uIntensity;
float uProgress;
float2 uImageSize1;
float2 uImageSize2;
float2 uImageSize3;
float2 uImageOffset;
float uSaturation;
float4 uSourceRect; // Doesn't seem to be used, but included for parity.
float2 uZoom;

float3 diskSize;
float2 diskPower;

float2 RotatedBy(float2 v, float theta)
{
    float s = sin(theta);
    float c = cos(theta);
    return float2(v.x * c - v.y * s, v.x * s + v.y * c);
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float distortStrength = uColor.x;
    float blackholeRadius = uColor.y;
    float distortionAngle = uColor.z * 20;
    float offsetIntensity = uIntensity;
    float brightness = uOpacity;

    float2 targetCoords = (uTargetPosition - uScreenPosition) / uScreenResolution;
    float2 centerCoords = (coords - targetCoords) * (uScreenResolution / uScreenResolution.y);
    
    float offsetByNoise = tex2D(uImage1, centerCoords * 0.4 + float2(0, uTime * 0.7));
    float distanceFromCenter = dot(centerCoords, centerCoords) + offsetByNoise * offsetIntensity;
    float angle = distortStrength * distortionAngle * exp(-distanceFromCenter / blackholeRadius);
    float2 distortedCoords = RotatedBy(coords - 0.5, angle) + 0.5;
    
    float4 color = tex2D(uImage0, distortedCoords);
    
    float4 brightColor = float4(uSecondaryColor, 1) * brightness;
    float brightInterpolant = 1 - pow(abs(distanceFromCenter / blackholeRadius / diskSize.x), diskPower.x);
    color = lerp(color, brightColor, saturate(brightInterpolant));

    float4 diskColor = float4(uSecondaryColor, 1);
    float diskInterpolant = 1 - pow(abs(distanceFromCenter / blackholeRadius / diskSize.y), diskPower.y);
    color = lerp(color, diskColor, saturate(diskInterpolant));
    
    float4 blackColor = float4(0, 0, 0, 1);
    float blackInterpolant = distanceFromCenter / blackholeRadius < diskSize.z ? 1 : 0;
    color = lerp(color, blackColor, saturate(blackInterpolant));
    
    return color;
}

technique Technique1
{
    pass Blackhole
    {
        PixelShader = compile ps_3_0 PixelShaderFunction();
    }
}