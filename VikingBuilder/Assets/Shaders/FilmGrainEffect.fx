#include "VikingMacros.fxh"

float2 TexelSize;
float2 GrainOffset;
float GrainStrength;
float GrainSize;
float BlurRadius;
float3 TintColor;
float TintStrength;

#if OPENGL

texture ScreenTexture;
sampler2D ScreenSampler : register(s0) = sampler_state
{
    Texture = <ScreenTexture>;
    MinFilter = Linear;
    MagFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};
#define SAMPLE_SCREEN(coords) tex2D(ScreenSampler, coords)

#elif VULKAN

Texture2D<float4> ScreenTexture : register(t0);
sampler ScreenSampler : register(s0) = sampler_state
{
    Texture = (ScreenTexture);
    MinFilter = Linear;
    MagFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};
#define SAMPLE_SCREEN(coords) ScreenTexture.Sample(ScreenSampler, coords)

#else

Texture2D ScreenTexture : register(t0);
sampler ScreenSampler : register(s0) = sampler_state
{
    Texture = (ScreenTexture);
    MinFilter = Linear;
    MagFilter = Linear;
    AddressU = Clamp;
    AddressV = Clamp;
};
#define SAMPLE_SCREEN(coords) ScreenTexture.Sample(ScreenSampler, coords)

#endif

struct VertexShaderOutput
{
    float4 Position : SV_Position0;
    float4 Color : COLOR0;
    float2 TexCoord : TEXCOORD0;
};

float hash12(float2 p)
{
    float3 p3 = frac(float3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return frac((p3.x + p3.y) * p3.z);
}

float3 filmGrainNoise(float2 cell)
{
    float2 seedA = cell;
    float2 seedB = cell + float2(19.7, 7.3);

    // Triangular distribution (zero-mean, Gaussian-like) for organic 35mm grain
    float lumaGrain = hash12(seedA) - hash12(seedB);

    // Subtle color-negative dye-cloud variation
    float rChroma = (hash12(seedA + float2(5.1, 2.3)) - 0.5) * 0.35;
    float bChroma = (hash12(seedB + float2(3.7, 8.9)) - 0.5) * 0.35;
    float3 chromaGrain = float3(rChroma, -0.5 * (rChroma + bChroma), bChroma);

    return float3(lumaGrain, lumaGrain, lumaGrain) + chromaGrain * 0.25;
}

float4 FilmGrainPS(VertexShaderOutput input) : SV_TARGET
{
    float2 uv = input.TexCoord;

    // 1. Slight 5-tap optical softness / blur
    float2 offset = TexelSize * BlurRadius;
    float3 c0 = SAMPLE_SCREEN(uv).rgb;
    float3 c1 = SAMPLE_SCREEN(uv + float2(-offset.x, -offset.y)).rgb;
    float3 c2 = SAMPLE_SCREEN(uv + float2( offset.x, -offset.y)).rgb;
    float3 c3 = SAMPLE_SCREEN(uv + float2(-offset.x,  offset.y)).rgb;
    float3 c4 = SAMPLE_SCREEN(uv + float2( offset.x,  offset.y)).rgb;
    float3 color = c0 * 0.52 + (c1 + c2 + c3 + c4) * 0.12;

    // 2. Pull colors slightly toward a common grayish-blue tone
    float luma = dot(color, float3(0.2126, 0.7152, 0.0722));
    float tintLuma = max(dot(TintColor, float3(0.2126, 0.7152, 0.0722)), 0.001);
    float3 normalizedTint = TintColor / tintLuma;
    float3 harmonized = lerp(luma * normalizedTint, TintColor, 0.25);
    color = lerp(color, harmonized, TintStrength);

    // 3. Modern 35mm film grain (static, tracks camera pan, midtone-weighted)
    float2 pixelPos = uv / max(TexelSize, float2(0.00001, 0.00001)) + GrainOffset;
    float2 grainCell = floor(pixelPos / max(GrainSize, 0.5));
    float3 grain = filmGrainNoise(grainCell);

    float postLuma = dot(color, float3(0.2126, 0.7152, 0.0722));
    float grainResponse = lerp(0.35, 1.0, saturate(4.0 * postLuma * (1.0 - postLuma)));
    color += grain * (GrainStrength * grainResponse);

    return float4(saturate(color), 1.0) * input.Color;
}

technique FilmGrain
{
    pass Pass0
    {
        PixelShader = compile PS_SHADERMODEL FilmGrainPS();
    }
}

