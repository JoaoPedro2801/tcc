using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class CascadeJonswapOceanGenerator : MonoBehaviour
{
    public ComputeShader computeShader;
    public RenderTexture[] renderTexture;
    public RenderTexture[] timeEvolvedTex;
    public RenderTexture[] PingTex;
    public RenderTexture[] PongTex;
    public RenderTexture[] NormalPingTex;
    public RenderTexture[] NormalPongTex;
    public RenderTexture[] SlopeSpectrumlTex;
    public RenderTexture[] NormalTex;
    public RenderTexture[] DisplacementSpectrumTex;
    public RenderTexture[] DisplacementPingTex;
    public RenderTexture[] DisplacementPongTex;
    public RenderTexture[] DerivativeXSpectrumTex;
    public RenderTexture[] DerivativeZSpectrumTex;
    public RenderTexture[] DerivativeXPingTex;
    public RenderTexture[] DerivativeZPingTex;
    public RenderTexture[] DerivativeXPongTex;
    public RenderTexture[] DerivativeZPongTex;
    public RenderTexture[] DerivativesTex;
    public RenderTexture[] FoamTex;
    public float lambda = 1.0f;
    public Vector2 windDirection;
    public float windSpeed;
    public float patchSize;
    public float fetch = 100000f;
    public float gamma = 3.3f;
    public float[] foamThreshold = {0, 0, 0};
    public float[] foamDecayRate = {0, 0, 0};
    public float[] foamSoftness = {0, 0, 0};
    public int directionalSpread = 4;
    public RawImage rawImage;
    private float m = 2;
    private float s;
    public int N; 
    public float heightScale = 1.0f;
    public float normalStrength = 0.5f;
    public int numCascades = 3;
    public float[] patchSizes = new float[] { 500f, 27f, 5f };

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
    private int kernelGenerateFoamMask;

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
        kernelGenerateFoamMask = computeShader.FindKernel("GenerateFoamMask");

        renderTexture = new RenderTexture[numCascades];
        timeEvolvedTex = new RenderTexture[numCascades];
        PingTex = new RenderTexture[numCascades];
        PongTex = new RenderTexture[numCascades];
        NormalPingTex = new RenderTexture[numCascades];
        NormalPongTex = new RenderTexture[numCascades];
        SlopeSpectrumlTex = new RenderTexture[numCascades];
        NormalTex = new RenderTexture[numCascades];
        DisplacementSpectrumTex = new RenderTexture[numCascades];
        DisplacementPingTex = new RenderTexture[numCascades];
        DisplacementPongTex = new RenderTexture[numCascades];
        DerivativeXSpectrumTex = new RenderTexture[numCascades];
        DerivativeZSpectrumTex = new RenderTexture[numCascades];
        DerivativeXPingTex = new RenderTexture[numCascades];
        DerivativeZPingTex = new RenderTexture[numCascades];
        DerivativeXPongTex = new RenderTexture[numCascades];
        DerivativeZPongTex = new RenderTexture[numCascades];
        DerivativesTex = new RenderTexture[numCascades];
        FoamTex = new RenderTexture[numCascades];

        for (int c = 0; c < numCascades; c++)
        {
            renderTexture[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            renderTexture[c].enableRandomWrite = true;
            renderTexture[c].Create();

            timeEvolvedTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            timeEvolvedTex[c].enableRandomWrite = true;
            timeEvolvedTex[c].Create();

            PingTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            PingTex[c].enableRandomWrite = true;
            PingTex[c].wrapMode = TextureWrapMode.Repeat;
            PingTex[c].Create();
            
            PongTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            PongTex[c].enableRandomWrite = true;
            PongTex[c].wrapMode = TextureWrapMode.Repeat;
            PongTex[c].Create();

            NormalPingTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            NormalPingTex[c].enableRandomWrite = true;
            NormalPingTex[c].Create();

            NormalPongTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            NormalPongTex[c].enableRandomWrite = true;
            NormalPongTex[c].Create();

            SlopeSpectrumlTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            SlopeSpectrumlTex[c].enableRandomWrite = true;
            SlopeSpectrumlTex[c].Create();

            NormalTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            NormalTex[c].enableRandomWrite = true;
            NormalTex[c].filterMode = FilterMode.Bilinear;
            NormalTex[c].wrapMode = TextureWrapMode.Repeat;
            NormalTex[c].Create();

            DisplacementSpectrumTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DisplacementSpectrumTex[c].enableRandomWrite = true;
            DisplacementSpectrumTex[c].Create();

            DisplacementPingTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DisplacementPingTex[c].enableRandomWrite = true;
            DisplacementPingTex[c].wrapMode = TextureWrapMode.Repeat;
            DisplacementPingTex[c].Create();

            DisplacementPongTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DisplacementPongTex[c].enableRandomWrite = true;
            DisplacementPongTex[c].wrapMode = TextureWrapMode.Repeat;
            DisplacementPongTex[c].Create();

            DerivativeXSpectrumTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativeXSpectrumTex[c].enableRandomWrite = true;
            DerivativeXSpectrumTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativeXSpectrumTex[c].Create();

            DerivativeZSpectrumTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativeZSpectrumTex[c].enableRandomWrite = true;
            DerivativeZSpectrumTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativeZSpectrumTex[c].Create();

            DerivativeXPingTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativeXPingTex[c].enableRandomWrite = true;
            DerivativeXPingTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativeXPingTex[c].Create();

            DerivativeZPingTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativeZPingTex[c].enableRandomWrite = true;
            DerivativeZPingTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativeZPingTex[c].Create();

            DerivativeXPongTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativeXPongTex[c].enableRandomWrite = true;
            DerivativeXPongTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativeXPongTex[c].Create();

            DerivativeZPongTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativeZPongTex[c].enableRandomWrite = true;
            DerivativeZPongTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativeZPongTex[c].Create();

            DerivativesTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            DerivativesTex[c].enableRandomWrite = true;
            DerivativesTex[c].filterMode = FilterMode.Bilinear;
            DerivativesTex[c].wrapMode = TextureWrapMode.Repeat;
            DerivativesTex[c].Create();

            FoamTex[c] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat);
            FoamTex[c].enableRandomWrite = true;
            FoamTex[c].filterMode = FilterMode.Bilinear;
            FoamTex[c].wrapMode = TextureWrapMode.Repeat;
            FoamTex[c].Create();

            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = FoamTex[c];
            GL.Clear(false, true, Color.clear);
            RenderTexture.active = previous;

            float kMin = (c == 0) ? 0.0001f : (2f * Mathf.PI) / patchSizes[c];
            float kMax = (c == numCascades - 1) ? 9999f : (2f * Mathf.PI) / patchSizes[c + 1];

            computeShader.SetFloat("patchSize", patchSizes[c]);
            computeShader.SetFloat("kMin", kMin);
            computeShader.SetFloat("kMax", kMax);
            computeShader.SetInt("N", N);
            computeShader.SetFloat("heightScale", heightScale);
            computeShader.SetFloat("windSpeed", windSpeed);
            computeShader.SetFloat("fetch", fetch);
            computeShader.SetFloat("gamma", gamma);
            computeShader.SetVector("windDirection", windDirection);
            int cascadeSpread = directionalSpread;

            for (int i = 0; i < c; i++)
            {
                cascadeSpread = Mathf.Max(1, cascadeSpread / 2);
            }

            float directionalNormalization =
                CalculateDirectionalNormalization(cascadeSpread);

            computeShader.SetFloat("directionalSpread", cascadeSpread);
            computeShader.SetFloat(
                "directionalNormalization",
                directionalNormalization
            );

            computeShader.SetTexture(kernelInit, "Result", renderTexture[c]);
            computeShader.Dispatch(kernelInit, renderTexture[c].width / 8, renderTexture[c].height / 8, 1);

            oceanMaterial.SetTexture($"_DisplacementMap{c}", PongTex[c]);
            oceanMaterial.SetTexture($"_NormalMap{c}", NormalTex[c]);
            oceanMaterial.SetFloat($"_PatchSize{c}", patchSizes[c]);
            oceanMaterial.SetTexture($"_DerivTex{c}", DerivativesTex[c]);
            oceanMaterial.SetTexture($"_FoamTex{c}", FoamTex[c]);
        }
    }

    void Update()
    {
        computeShader.SetFloat("time", Time.time);
        computeShader.SetFloat("deltaTime", Time.deltaTime);
        computeShader.SetFloat("lambda", lambda);
        computeShader.SetFloat("normalStrength", normalStrength);
        s = math.log2(N);

        for (int c = 0; c < numCascades; c++)
        {
            computeShader.SetFloat("patchSize", patchSizes[c]);
            computeShader.SetFloat("foamThreshold", foamThreshold[c]);
            computeShader.SetFloat("foamDecayRate", foamDecayRate[c]);
            computeShader.SetFloat("foamSoftness", foamSoftness[c]);
            SetTextures(c);

            computeShader.Dispatch(kernelUpdate, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelHorizDisp, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelDerivativeSpectrum, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelSlopeSpectrum, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelBitRevHor, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelBitRevDerivativesHor, N / 8, N / 8, 1);

            for (int i = 1; i <= s; i++)
            {
                m = math.pow(2, i);
                computeShader.SetInt("m", (int)m);
                computeShader.Dispatch(kernelIFFTHor, N / 8, N / 8, 1);
            }

            computeShader.Dispatch(kernelBitRevVert, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelBitRevDerivativesVert, N / 8, N / 8, 1);

            for (int j = 1; j <= s; j++)
            {
                m = math.pow(2, j);
                computeShader.SetInt("m", (int)m);
                computeShader.Dispatch(kernelIFFTVert, N / 8, N / 8, 1);
            }

            computeShader.Dispatch(kernelCenterCorrection, N / 8, N / 8, 1);
            computeShader.Dispatch(kernelGenerateNormalMap, N / 8, N / 8, 1);
            //computeShader.Dispatch(kernelGenerateFoamMask, N / 8, N / 8, 1);
        }

        computeShader.SetFloat("patchSize0", patchSizes[0]);
        computeShader.SetFloat("patchSize1", patchSizes[1]);
        computeShader.SetFloat("patchSize2", patchSizes[2]);
        computeShader.SetFloat("t0", foamThreshold[0]);
        computeShader.SetFloat("t1", foamThreshold[1]);
        computeShader.SetFloat("t2", foamThreshold[2]);
        computeShader.SetFloat("s0", foamSoftness[0]);
        computeShader.SetFloat("s1", foamSoftness[1]);
        computeShader.SetFloat("s2", foamSoftness[2]);
        computeShader.SetFloat("d0", foamDecayRate[0]);
        computeShader.SetFloat("d1", foamDecayRate[1]);
        computeShader.SetFloat("d2", foamDecayRate[2]);

        computeShader.SetTexture(kernelGenerateFoamMask, "derivative0", DerivativesTex[0]);
        computeShader.SetTexture(kernelGenerateFoamMask, "derivative1", DerivativesTex[1]);
        computeShader.SetTexture(kernelGenerateFoamMask, "derivative2", DerivativesTex[2]);
        computeShader.SetTexture(kernelGenerateFoamMask, "FoamTex0", FoamTex[0]);
        computeShader.SetTexture(kernelGenerateFoamMask, "FoamTex1", FoamTex[1]);
        computeShader.SetTexture(kernelGenerateFoamMask, "FoamTex2", FoamTex[2]);

        computeShader.Dispatch(kernelGenerateFoamMask, N / 8, N / 8, 1);
    }

    void SetTextures(int c)
    {
        computeShader.SetTexture(kernelUpdate, "H0Tex", renderTexture[c]);
        computeShader.SetTexture(kernelUpdate, "H0ktTex", timeEvolvedTex[c]);

        computeShader.SetTexture(kernelBitRevHor, "H0ktTex", timeEvolvedTex[c]);
        computeShader.SetTexture(kernelBitRevHor, "PingTex", PingTex[c]);
        computeShader.SetTexture(kernelBitRevHor, "NormalPingTex", NormalPingTex[c]);
        computeShader.SetTexture(kernelBitRevHor, "SlopeSpectrumlTex", SlopeSpectrumlTex[c]);
        computeShader.SetTexture(kernelBitRevHor, "DisplacementSpectrumTex", DisplacementSpectrumTex[c]);
        computeShader.SetTexture(kernelBitRevHor, "DisplacementPingTex", DisplacementPingTex[c]);

        computeShader.SetTexture(kernelBitRevVert, "PingTex", PingTex[c]);
        computeShader.SetTexture(kernelBitRevVert, "PongTex", PongTex[c]);
        computeShader.SetTexture(kernelBitRevVert, "NormalPingTex", NormalPingTex[c]);
        computeShader.SetTexture(kernelBitRevVert, "NormalPongTex", NormalPongTex[c]);
        computeShader.SetTexture(kernelBitRevVert, "DisplacementPingTex", DisplacementPingTex[c]);
        computeShader.SetTexture(kernelBitRevVert, "DisplacementPongTex", DisplacementPongTex[c]);

        computeShader.SetTexture(kernelIFFTHor, "PingTex", PingTex[c]);
        computeShader.SetTexture(kernelIFFTHor, "NormalPingTex", NormalPingTex[c]);
        computeShader.SetTexture(kernelIFFTHor, "DisplacementPingTex", DisplacementPingTex[c]);

        computeShader.SetTexture(kernelIFFTVert, "PongTex", PongTex[c]);
        computeShader.SetTexture(kernelIFFTVert, "NormalPongTex", NormalPongTex[c]);
        computeShader.SetTexture(kernelIFFTVert, "DisplacementPongTex", DisplacementPongTex[c]);

        computeShader.SetTexture(kernelCenterCorrection, "PongTex", PongTex[c]);
        computeShader.SetTexture(kernelCenterCorrection, "NormalPongTex", NormalPongTex[c]);
        computeShader.SetTexture(kernelCenterCorrection, "DisplacementPongTex", DisplacementPongTex[c]);

        computeShader.SetTexture(kernelSlopeSpectrum, "SlopeSpectrumlTex", SlopeSpectrumlTex[c]);
        computeShader.SetTexture(kernelSlopeSpectrum, "H0ktTex", timeEvolvedTex[c]);

        computeShader.SetTexture(kernelGenerateNormalMap, "NormalPongTex", NormalPongTex[c]);
        computeShader.SetTexture(kernelGenerateNormalMap, "NormalTex", NormalTex[c]);

        computeShader.SetTexture(kernelHorizDisp, "H0ktTex", timeEvolvedTex[c]);
        computeShader.SetTexture(kernelHorizDisp, "DisplacementSpectrumTex", DisplacementSpectrumTex[c]);

        computeShader.SetTexture(kernelDerivativeSpectrum, "DisplacementSpectrumTex", DisplacementSpectrumTex[c]);
        computeShader.SetTexture(kernelDerivativeSpectrum, "DisplacementDerivativeXSpectrumTex", DerivativeXSpectrumTex[c]);
        computeShader.SetTexture(kernelDerivativeSpectrum, "DisplacementDerivativeZSpectrumTex", DerivativeZSpectrumTex[c]);

        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeXSpectrumTex", DerivativeXSpectrumTex[c]);
        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeZSpectrumTex", DerivativeZSpectrumTex[c]);
        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeXPingTex", DerivativeXPingTex[c]);
        computeShader.SetTexture(kernelBitRevDerivativesHor, "DisplacementDerivativeZPingTex", DerivativeZPingTex[c]);

        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeXPingTex", DerivativeXPingTex[c]);
        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeZPingTex", DerivativeZPingTex[c]);
        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeXPongTex", DerivativeXPongTex[c]);
        computeShader.SetTexture(kernelBitRevDerivativesVert, "DisplacementDerivativeZPongTex", DerivativeZPongTex[c]);

        computeShader.SetTexture(kernelIFFTHor, "DisplacementDerivativeXPingTex", DerivativeXPingTex[c]);
        computeShader.SetTexture(kernelIFFTHor, "DisplacementDerivativeZPingTex", DerivativeZPingTex[c]);

        computeShader.SetTexture(kernelIFFTVert, "DisplacementDerivativeXPongTex", DerivativeXPongTex[c]);
        computeShader.SetTexture(kernelIFFTVert, "DisplacementDerivativeZPongTex", DerivativeZPongTex[c]);

        computeShader.SetTexture(kernelCenterCorrection, "DisplacementDerivativeXPongTex", DerivativeXPongTex[c]);
        computeShader.SetTexture(kernelCenterCorrection, "DisplacementDerivativeZPongTex", DerivativeZPongTex[c]);

        computeShader.SetTexture(kernelGenerateNormalMap, "DisplacementDerivativeXPongTex", DerivativeXPongTex[c]);
        computeShader.SetTexture(kernelGenerateNormalMap, "DisplacementDerivativeZPongTex", DerivativeZPongTex[c]);
        computeShader.SetTexture(kernelGenerateNormalMap, "DerivativesTex", DerivativesTex[c]);

        //computeShader.SetTexture(kernelGenerateFoamMask, "DerivativesTex", DerivativesTex[c]);
        //computeShader.SetTexture(kernelGenerateFoamMask, "FoamTex", FoamTex[c]);
    }
    
    private float CalculateDirectionalNormalization(int s)
    {
        double normalization = 1.0 / (2.0 * Math.PI);

        for (int i = 0; i < s; i++)
        {
            normalization *= (2.0 * (i + 1)) / (2.0 * i + 1);
        }

        return (float)normalization;
    }
}
