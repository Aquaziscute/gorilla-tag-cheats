using System;
using NeonPlatforms;

int failed = 0, total = 0;
void Check(string name, bool ok) { total++; if (!ok) failed++; Console.WriteLine((ok ? "PASS " : "FAIL ") + name); }

Check("modded room allowed", RoomGate.IsAllowed(true, true, "forest|DEFAULT|MODDED_Infection"));
Check("normal room blocked", !RoomGate.IsAllowed(true, true, "forest|DEFAULT|Infection"));
Check("no join event blocked", !RoomGate.IsAllowed(false, true, "MODDED_Casual"));
Check("not in room blocked", !RoomGate.IsAllowed(true, false, "MODDED_Casual"));
Check("unknown mode blocked", !RoomGate.IsAllowed(true, true, null));

var b = new BoostedValue(); float v = 6.5f;
for (int i = 0; i < 1000; i++) v = b.Apply(v, 1.4f);
Check("boost never stacks", v == 6.5f * 1.4f);
Check("turning off restores", b.Restore(v) == 6.5f);
Check("second restore does nothing", b.Restore(3f) == 3f);
v = b.Apply(6.5f, 1.4f); v = b.Apply(8.5f, 1.4f);
Check("follows game's new value (tagged)", v == 8.5f * 1.4f && b.Restore(v) == 8.5f);
b.Apply(6.5f, 1.4f);
Check("restore keeps a value the game just set", b.Restore(8.5f) == 8.5f);
v = b.Apply(6.5f, 1.4f); v = b.Apply(v, 2f);
Check("changing multiplier uses the base", v == 13f);

var p = new PressEdge();
Check("held at start ignored", !p.Pressed(true));
p.Pressed(false);
Check("press fires once", p.Pressed(true) && !p.Pressed(true));

Console.WriteLine($"{total - failed}/{total} passed");
return failed;
