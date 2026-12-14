public static class PublicationPolicy
{
    public static bool CanPublish(string inputPath, string outputPath,
        bool outputExists, bool overwriteAuthorized) =>
        !string.Equals(inputPath, outputPath, StringComparison.Ordinal)
        && (!outputExists || overwriteAuthorized);
}
