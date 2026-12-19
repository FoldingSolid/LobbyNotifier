using System;
using System.IO;
using System.Linq;

namespace LobbyNotifier.Audio;

internal static class Sounds
{
    public static readonly string[] Extensions = { ".ogg", ".wav", ".mp3" };

    public static string Find(string folder, string stem, string configured)
    {
        if (!string.IsNullOrWhiteSpace(configured))
        {
            string path = Path.GetFullPath(Path.Combine(folder, configured.Trim()));
            if (new Uri(path).IsUnc || !Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
                throw new IOException("Expected a local OGG, WAV or MP3 file.");
            if (!File.Exists(path)) throw new FileNotFoundException(path);
            return path;
        }
        var files = Directory.GetFiles(folder);
        foreach (string name in new[] { stem, stem + "Alert" })
            foreach (string ext in Extensions)
                foreach (string path in files)
                    if (string.Equals(Path.GetFileName(path), name + ext, StringComparison.OrdinalIgnoreCase))
                        return path;
        return null;
    }

    public const int Rate = 44100;

    public static float[] Chime(bool join)
    {
        var samples = new float[Rate / 4];
        int half = samples.Length / 2;
        for (int i = 0; i < samples.Length; i++)
        {
            double t = (double)(i % half) / Rate;
            double hz = (i < half) == join ? 554.37 : 830.61;
            samples[i] = (float)(0.32 * Math.Sin(2 * Math.PI * hz * t) * Math.Sin(Math.PI * (i % half) / half));
        }
        return samples;
    }
}
