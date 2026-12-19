using System;
using System.Linq;

namespace LobbyNotifier.Networking;

internal sealed class AlertPolicy
{
    private readonly double[] last = { double.NegativeInfinity, double.NegativeInfinity };

    public static bool Accept(bool local, bool master, bool hostOnly, bool suppress, bool transitioning) =>
        !local && (!hostOnly || master) && !(suppress && transitioning);

    public bool CanPlay(bool join, double time, float interval)
    {
        int i = join ? 0 : 1;
        if (time - last[i] < interval) return false;
        last[i] = time;
        return true;
    }

    public static string Label(string nickname, bool join)
    {
        string name = new string((nickname ?? "").Where(c => !char.IsControl(c) &&
            c != '\u2028' && c != '\u2029').Take(40).ToArray()).Trim();
        if (name.Length > 0 && char.IsHighSurrogate(name[name.Length - 1])) name = name.Substring(0, name.Length - 1);
        return (name.Length == 0 ? "Player" : name) + (join ? " joined" : " left");
    }
}
