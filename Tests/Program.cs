using LobbyNotifier.Audio;
using LobbyNotifier.Networking;

int passed = 0;
void Check(bool test, string name)
{
    if (!test) throw new Exception(name);
    Console.WriteLine($"OK {++passed} {name}");
}

Check(!AlertPolicy.Accept(true, true, false, false, false), "ignore local player");
Check(AlertPolicy.Accept(false, true, true, true, false), "host receives join during play");
Check(!AlertPolicy.Accept(false, false, true, false, false), "host-only");
Check(AlertPolicy.Accept(false, false, false, false, false), "client opt-in");
Check(!AlertPolicy.Accept(false, true, true, true, true), "transition suppression");
Check(AlertPolicy.Accept(false, true, true, false, true), "transition opt-in");
var policy = new AlertPolicy();
Check(policy.CanPlay(true, 0, 1), "first join");
Check(!policy.CanPlay(true, 0.99, 1), "join cooldown");
Check(policy.CanPlay(false, 0.99, 1), "leave cooldown independent");
Check(policy.CanPlay(true, 1, 1), "cooldown ends");
Check(policy.CanPlay(true, 1, 0), "cooldown disabled");
Check(AlertPolicy.Label(null, false) == "Player left", "empty nickname");
Check(AlertPolicy.Label("Joe\n", true) == "Joe joined", "single line");
var up = Sounds.Chime(true);
var down = Sounds.Chime(false);
Check(up.Length == Sounds.Rate / 4 && !up.SequenceEqual(down), "distinct quarter-second chimes");
Check(up.Concat(down).All(x => Math.Abs(x) <= 0.33f) && up.Max() > 0.25f, "signal level");
var dir = Directory.CreateTempSubdirectory();
try
{
    string Find(string path = "") => Sounds.Find(dir.FullName, "Join", path);
    Check(Find() == null, "fallback without files");
    File.WriteAllText(Path.Combine(dir.FullName, "JoinAlert.wav"), "");
    Check(Find().EndsWith("JoinAlert.wav"), "alternate filename");
    File.WriteAllText(Path.Combine(dir.FullName, "JOIN.ogg"), "");
    Check(Find().EndsWith(".ogg"), "case insensitive discovery");
    Check(Find("JoinAlert.wav").EndsWith(".wav"), "explicit override");
    Check(Sounds.Find(dir.FullName, "Leave", "") == null, "join override leaves game departure cue intact");
    File.WriteAllText(Path.Combine(dir.FullName, "LeaveAlert.mp3"), "");
    Check(Sounds.Find(dir.FullName, "Leave", "").EndsWith("LeaveAlert.mp3"), "separate departure override");
    try { Find("missing.wav"); throw new Exception("accepted missing file"); }
    catch (FileNotFoundException) { Check(true, "missing custom file triggers fallback"); }
    try { Find("bad.txt"); throw new Exception("accepted invalid file"); }
    catch (IOException) { Check(true, "reject unsupported format"); }
}
finally { dir.Delete(true); }
