using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class JonswapOceanGenerator : MonoBehaviour
{
    public ComputeShader computeShader;
    public RenderTexture renderTexture;
    public RenderTexture timeEvolvedTex;
    public RenderTexture PingTex;
    public RenderTexture PongTex;
    public RenderTexture NormalPingTex;
    public RenderTexture NormalPongTex;
    public RenderTexture SlopeSpectrumlTex;
    public RenderTexture NormalTex;
    public RenderTexture DisplacementSpectrumTex;
    public RenderTexture DisplacementPingTex;
    public RenderTexture DisplacementPongTex;
    public RenderTexture DerivativeXSpectrumTex;
    public RenderTexture DerivativeZSpectrumTex;
    public RenderTexture DerivativeXPingTex;
    public RenderTexture DerivativeZPingTex;
    public RenderTexture DerivativeXPongTex;
    public RenderTexture DerivativeZPongTex;
    public RenderTexture FoamTex;
    public float lambda = 1.0f;
    public Vector2 windDirection;
    public float windSpeed;
    public float patchSize;
    public float fetch = 100000f;
    public float gamma = 3.3f;
    public float foamThreshold;
    public float foamDecayRate;
    public RawImage rawImage;
    private float m = 2;
    private float s;
    public int N; 
    public float heightScale = 1.0f;
    public float normalStrength = 0.5f;

    private int kernelInit;
    private int kernelUpdate;
    private int kernelBitRevHor;
    private int kernelBitRevVert;
    private int kernelIFFTHor;
    private int kernelIFFTVert;
    private int kernelCenterCorrection;
    private int kernelSlopeSpectrum;
    private int kernelGenerateNormalMap;
    private int kernelHorizDisp;
    private int kernelDerivativeSpectrum;
    private int kernelBitRevDerivativesHor;
    private int kernelBitRevDerivativesVert;

    public Material oceanMaterial;

    void Start()
    {
        kernelInit = computeShader.FindKernel("CSMain");
        kernelUpdate = computeShader.FindKernel("TimeEvolution");
        kernelBitRevHor = computeShader.FindKernel("BitReversal_Horizontal");
        kernelBitRevVert = computeShader.FindKernel("BitReversal_Vertical");
        kernelIFFTHor = computeShader.FindKernel("IFFT_Horizontal");
        kernelIFFTVert = computeShader.FindKernel("IFFT_Vertical");
        kernelCenterCorrection = computeShader.FindKernel("CenterCorrection");
        kernelSlopeSpectrum = computeShader.FindKernel("GenerateSlopeSpectrum");
        kernelGenerateNormalMap = computeShader.FindKernel("GenerateNormalMap");
        kernelHorizDisp = computeShader.FindKernel("HorizontalDisplacementSpectrum");
        kernelDerivativeSpectrum = computeShader.FindKernel("GenerateDisplacementDerivativeSpectrum");
        kernelBitRevDerivativesHor = computeShader.FindKernel("BitReversal_Derivatives_Horizontal");
        kernelBitRevDerivativesVert = computeShader.FindKernel("BitReversal_Derivatives_Vertical");

        renderTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        renderTexture.enableRandomWrite = true;
        renderTexture.Create();

        timeEvolvedTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        timeEvolvedTex.enableRandomWrite = true;
        timeEvolvedTex.Create();

        PingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        PingTex.enableRandomWrite = true;
        PingTex.wrapMode = TextureWrapMode.Repeat;
        PingTex.Create();

        PongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        PongTex.enableRandomWrite = true;
        PongTex.wrapMode = TextureWrapMode.Repeat;
        PongTex.Create();

        NormalPingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        NormalPingTex.enableRandomWrite = true;
        NormalPingTex.Create();

        NormalPongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        NormalPongTex.enableRandomWrite = true;
        NormalPongTex.Create();

        SlopeSpectrumlTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        SlopeSpectrumlTex.enableRandomWrite = true;
        SlopeSpectrumlTex.Create();

        NormalTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        NormalTex.enableRandomWrite = true;
        NormalTex.filterMode = FilterMode.Bilinear;
        NormalTex.wrapMode = TextureWrapMode.Repeat;
        NormalTex.Create();

        DisplacementSpectrumTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DisplacementSpectrumTex.enableRandomWrite = true;
        DisplacementSpectrumTex.Create();

        DisplacementPingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DisplacementPingTex.enableRandomWrite = true;
        DisplacementPingTex.wrapMode = TextureWrapMode.Repeat;
        DisplacementPingTex.Create();

        DisplacementPongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DisplacementPongTex.enableRandomWrite = true;
        DisplacementPongTex.wrapMode = TextureWrapMode.Repeat;
        DisplacementPongTex.Create();

        DerivativeXSpectrumTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DerivativeXSpectrumTex.enableRandomWrite = true;
        DerivativeXSpectrumTex.Create();


        DerivativeZSpectrumTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DerivativeZSpectrumTex.enableRandomWrite = true;
        DerivativeZSpectrumTex.Create();


        DerivativeXPingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DerivativeXPingTex.enableRandomWrite = true;
        DerivativeXPingTex.Create();


        DerivativeZPingTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DerivativeZPingTex.enableRandomWrite = true;
        DerivativeZPingTex.Create();


        DerivativeXPongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DerivativeXPongTex.enableRandomWrite = true;
        DerivativeXPongTex.Create();


        DerivativeZPongTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        DerivativeZPongTex.enableRandomWrite = true;
        DerivativeZPongTex.Create();

        FoamTex = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBFloat);
        FoamTex.enableRandomWrite = true;
        FoamTex.wrapMode = TextureWrapMode.Repeat;
        FoamTex.Create();

        computeShader.SetTexture(kernelInit, "Result", renderTexture);

        computeShader.SetTexture(kernelUpdate, "H0Tex", renderTexture);
        computeShader.SetTexture(kernelUpdate, "H0ktTex", timeEvolvedTex);

        computeShader.SetTexture(kernelBitRevHor, "H0ktTex", timeEvolvedTex);
        computeShader.SetTexture(kernelBitRevHor, "PingTex", PingTex);
        computeShader.SetTexture(kernelBitRevHor, "NormalPingTex", NormalPingTex);
        computeShader.SetTexture(kernelBitRevHor, "SlopeSpectrumlTex", SlopeSpectrumlTex);
        computeShader.SetTexture(kernelBitRevHor, "DisplacementSpectrumTex", DisplacementSpectrumTex);
        computeShader.SetTexture(kernelBitRevHor, "DisplacementPingTex", DisplacementPingTex);

        computeShader.SetTexture(kernelBitRevVert, "PingTex", PingTex);
        computeShader.SetTexture(kernelBitRevVert, "PongTex", PongTex);
        computeShader.SetTexture(kernelBitRevVert, "NormalPingTex", NormalPingTex);
        computeShader.SetTexture(kernelBitRevVert, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelBitRevVert, "DisplacementPingTex", DisplacementPingTex);
        computeShader.SetTexture(kernelBitRevVert, "DisplacementPongTex", DisplacementPongTex);

        computeShader.SetTexture(kernelIFFTHor, "PingTex", PingTex);
        computeShader.SetTexture(kernelIFFTHor, "NormalPingTex", NormalPingTex);
        computeShader.SetTexture(kernelIFFTHor, "DisplacementPingTex", DisplacementPingTex);
        computeShader.SetTexture(kernelIFFTHor, "DisplacementDerivativeXPingTex", DerivativeXPingTex);
        computeShader.SetTexture(kernelIFFTHor, "DisplacementDerivativeZPingTex", DerivativeZPingTex);

        computeShader.SetTexture(kernelIFFTVert, "PongTex", PongTex);
        computeShader.SetTexture(kernelIFFTVert, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelIFFTVert, "DisplacementPongTex", DisplacementPongTex);
        computeShader.SetTexture(kernelIFFTVert, "DisplacementDerivativeXPongTex", DerivativeXPongTex);
        computeShader.SetTexture(kernelIFFTVert, "DisplacementDerivativeZPongTex", DerivativeZPongTex);

        computeShader.SetTexture(kernelCenterCorrection, "PongTex", PongTex);
        computeShader.SetTexture(kernelCenterCorrection, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelCenterCorrection, "DisplacementPongTex", DisplacementPongTex);
        computeShader.SetTexture(kernelCenterCorrection, "DisplacementDerivativeXPongTex", DerivativeXPongTex);
        computeShader.SetTexture(kernelCenterCorrection, "DisplacementDerivativeZPongTex", DerivativeZPongTex);

        computeShader.SetTexture(kernelSlopeSpectrum, "SlopeSpectrumlTex", SlopeSpectrumlTex);
        computeShader.SetTexture(kernelSlopeSpectrum, "H0ktTex", timeEvolvedTex);

        computeShader.SetTexture(kernelGenerateNormalMap, "NormalPongTex", NormalPongTex);
        computeShader.SetTexture(kernelGenerateNormalMap, "NormalTex", NormalTex);
        computeShader.SetTexture(kernelGenerateNormalMap, "DisplacementDerivativeXPongTex", DerivativeXPongTex);
        computeShader.SetTexture(kernelGenerateNormalMap, "DisplacementDerivativeZPongTex", DerivativeZPongTex);
        computeShader.SetTexture(kernelGenerateNormalMap, "FoamTex", FoamTex);

        computeShader.SetTexture(kernelHorizDisp, "H0ktTex", timeEvolvedTex);
        computeShader.SetTexture(kernelHorizDisp, "DisplacementSpectrumTex", DisplacementSpectrumTex);

        computeShader.SetTexture(kernelDerivativeSpectrum,"H0ktTex",timeEvolvedTex);
        computeShader.SetTexture(kernelDerivativeSpectrum, "DisplacementSpectrumTex", DisplacementSpectrumTex);
        computeShader.SetTexture(kernelDerivativeSpectrum, "DisplacementDerivativeXSpectrumTex", DerivativeXSpectrumTex);
        computeShader.SetTexture(kernelDerivativeSpectrum, "DisplacementDerivativeZSpectrumTex", DerivativeZSpectrumTex);

        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeXSpectrumTex", DerivativeXSpectrumTex);
        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeZSpectrumTex", DerivativeZSpectrumTex);
        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeXPingTex", DerivativeXPingTex);
        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeZPingTex", DerivativeZPingTex);

        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeXPingTex", DerivativeXPingTex);
        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeZPingTex", DerivativeZPingTex);
        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeXPongTex", DerivativeXPongTex);
        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeZPongTex", DerivativeZPongTex);

        computeShader.SetInt("N", N);
        computeShader.SetFloat("heightScale", heightScale);
        computeShader.SetFloat("normalStrength", normalStrength);
        computeShader.SetFloat("windSpeed", windSpeed);
        computeShader.SetFloat("patchSize", patchSize);
        computeShader.SetFloat("fetch", fetch);
        computeShader.SetFloat("gamma", gamma);
        computeShader.SetVector("windDirection", windDirection);
        computeShader.Dispatch(kernelInit, renderTexture.width / 8, renderTexture.height / 8, 1);
        rawImage.texture = NormalTex;

        oceanMaterial.SetTexture("_DisplacementMap", PongTex);
        oceanMaterial.SetTexture("_NormalMap", NormalTex);
        oceanMaterial.SetTexture("_FoamTex", FoamTex);
    }

    void Update()
    {
        computeShader.SetFloat("time", Time.time);
        computeShader.SetFloat("lambda", lambda);
        computeShader.SetFloat("foamThreshold", foamThreshold);
        computeShader.SetFloat("foamDecayRate", foamDecayRate);
        computeShader.Dispatch(kernelUpdate, timeEvolvedTex.width / 8, timeEvolvedTex.height / 8, 1);

        computeShader.Dispatch(kernelHorizDisp, DisplacementSpectrumTex.width / 8, DisplacementSpectrumTex.height / 8, 1);

        computeShader.Dispatch(kernelDerivativeSpectrum, DerivativeXSpectrumTex.width / 8, DerivativeXSpectrumTex.height / 8, 1);

        computeShader.Dispatch(kernelSlopeSpectrum, SlopeSpectrumlTex.width / 8, SlopeSpectrumlTex.height / 8, 1);

        computeShader.Dispatch(kernelBitRevHor, PingTex.width / 8, PingTex.height / 8, 1);

        computeShader.Dispatch(kernelBitRevDerivativesHor, DerivativeXPingTex.width / 8, DerivativeXPingTex.height / 8, 1);
        
        s = math.log2(N);

        for (int i = 1; i <= s; i++)
        {
            m = math.pow(2, i);
            computeShader.SetInt("m", (int)m);
            computeShader.Dispatch(kernelIFFTHor, PingTex.width / 8, PingTex.height / 8, 1);
        }

        computeShader.SetTexture(kernelBitRevVert, "PongTex", PongTex);
        computeShader.Dispatch(kernelBitRevVert, PongTex.width / 8, PongTex.height / 8, 1);
        computeShader.Dispatch(kernelBitRevDerivativesVert, DerivativeXPongTex.width / 8, DerivativeXPongTex.height / 8, 1);
        for (int j = 1; j <= s; j++)
        {
            m = math.pow(2, j);
            computeShader.SetInt("m", (int)m);
            computeShader.Dispatch(kernelIFFTVert, PongTex.width / 8, PongTex.height / 8, 1);
        }

        computeShader.Dispatch(kernelCenterCorrection, PongTex.width / 8, PongTex.height / 8, 1);

        computeShader.Dispatch(kernelGenerateNormalMap, NormalTex.width / 8, NormalTex.height / 8, 1);
    }
}
