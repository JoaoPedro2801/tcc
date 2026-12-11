#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

float GenerateValue(float x)
{
    return frac(sin(x * 2964.5654) * 2938.6238);
}

float2 GenerateDirection(float2 baseDirection, float spread, float seed)
{
    float baseAngle = atan2(baseDirection.y, baseDirection.x);
    float variation = lerp(-spread, spread, seed);
    float finalAngle = baseAngle + variation;
    return float2(cos(finalAngle), sin(finalAngle));
}

void GerstnerWaves_float(float3 positionWS, float amountOfWaves, float baseAmplitude, float baseK, float amplitudeMult, float kMult, float time, float2 baseDirection, float spread, out float DisplacementY, out float DisplacementX, out float DisplacementZ, out float3 newNormal)
{
    float waveHeight = 0.0;
    float waveXDisplacement = 0.0;
    float waveZDisplacement = 0.0;

    float currentAmplitude = baseAmplitude;
    float currentK = baseK;

    float3 tangent = float3(1.0, 0.0, 0.0);
    float3 binormal = float3(0.0, 0.0, 1.0);

    for(int i = 0; i < (int)amountOfWaves; i++)
    {
        float randDir  = GenerateValue(i * 3.141);
        float2 direction = GenerateDirection(baseDirection, spread, randDir);
        float3 newDirection = float3(direction.x, 0.0, direction.y);

        float omega = sqrt(9.8 * currentK);

        // A CORREÇÃO ESTÁ AQUI:
        // Q (steepness) é apenas um fator constante de segurança para evitar loops.
        // Ele não deve ser multiplicado por K.
        float steepness = 1.0 / amountOfWaves; 

        float theta = currentK * dot(positionWS, normalize(newDirection)) + time * omega;
        
        float y = sin(theta) * currentAmplitude;
        waveHeight += y;

        float x = cos(theta) * currentAmplitude * steepness * direction.x;
        waveXDisplacement += x;
        
        float z = cos(theta) * currentAmplitude * steepness * direction.y;
        waveZDisplacement += z;

        float WA = currentK * currentAmplitude;
        
        tangent.x -= steepness * WA * direction.x * direction.x * sin(theta);
        tangent.y += WA * direction.x * cos(theta);
        tangent.z -= steepness * WA * direction.x * direction.y * sin(theta);

        binormal.x -= steepness * WA * direction.x * direction.y * sin(theta);
        binormal.y += WA * direction.y * cos(theta);
        binormal.z -= steepness * WA * direction.y * direction.y * sin(theta);

        // Iteração Fractal
        currentAmplitude *= amplitudeMult;
        currentK *= kMult;
    }
    
    DisplacementY = waveHeight;
    DisplacementX = waveXDisplacement;
    DisplacementZ = waveZDisplacement;
    
    newNormal = normalize(cross(binormal, tangent));
}