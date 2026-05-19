using System;
using System.IO;
using System.Text;
using UnityEngine;

public static class WavEncoder
{
    public static byte[] FromFloatArray(float[] samples, int channels, int sampleRate)
    {
        byte[] pcm16 = FloatToPCM16(samples);
        return WriteWav(pcm16, channels, sampleRate, 16);
    }

    static byte[] FloatToPCM16(float[] samples)
    {
        int len = samples.Length;
        byte[] bytes = new byte[len * 2];
        int i = 0, bi = 0;
        while (i < len)
        {
            short s = (short)Mathf.Clamp(Mathf.RoundToInt(samples[i] * 32767f), short.MinValue, short.MaxValue);
            bytes[bi++] = (byte)(s & 0xff);
            bytes[bi++] = (byte)((s >> 8) & 0xff);
            i++;
        }
        return bytes;
    }

    static byte[] WriteWav(byte[] pcmData, int channels, int sampleRate, int bitsPerSample)
    {
        using (var ms = new MemoryStream())
        using (var writer = new BinaryWriter(ms, Encoding.ASCII))
        {
            int byteRate = sampleRate * channels * bitsPerSample / 8;
            int blockAlign = channels * bitsPerSample / 8;
            int subChunk2Size = pcmData.Length;
            int chunkSize = 36 + subChunk2Size;

            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(chunkSize);
            writer.Write(Encoding.ASCII.GetBytes("WAVE"));

            writer.Write(Encoding.ASCII.GetBytes("fmt "));
            writer.Write(16); 
            writer.Write((short)1);
            writer.Write((short)channels);
            writer.Write(sampleRate);
            writer.Write(byteRate);
            writer.Write((short)blockAlign);
            writer.Write((short)bitsPerSample);

            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(subChunk2Size);
            writer.Write(pcmData);

            writer.Flush();
            return ms.ToArray();
        }
    }
}
