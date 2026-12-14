var cases = new (string Name, string Input, string Output, bool Exists, bool Overwrite, bool Expected)[]
{
    ("distinct output", "input.pdf", "new.pdf", false, false, true),
    ("same path rejected", "input.pdf", "input.pdf", false, false, false),
    ("unauthorized overwrite rejected", "input.pdf", "old.pdf", true, false, false),
    ("authorized overwrite allowed", "input.pdf", "old.pdf", true, true, true),
    ("blank input rejected", " ", "new.pdf", false, false, false),
    ("blank output rejected", "input.pdf", "", false, false, false),
    ("tmp output rejected", "input.pdf", "draft.tmp", false, false, false),
    ("TMP output rejected", "input.pdf", "DRAFT.TMP", false, false, false)
};
var failures = 0;
foreach (var c in cases)
{
    var actual = PublicationPolicy.CanPublish(c.Input, c.Output, c.Exists, c.Overwrite);
    Console.WriteLine($"{c.Name}: expected={c.Expected}, actual={actual}");
    if (actual != c.Expected) failures++;
}
Console.WriteLine($"Total={cases.Length}, Passed={cases.Length - failures}, Failed={failures}");
return failures == 0 ? 0 : 1;
