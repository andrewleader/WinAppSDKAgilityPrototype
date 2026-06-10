#if WINDOWS
using System.Linq;

using Windows.ApplicationModel;
using Windows.Management.Deployment;

namespace WindowsAppSDK.ML.AgilityPrototype.Windows;

/// <summary>
/// Windows specific <see cref="IMachineLearningPlatform"/> implementation. It detects the
/// Windows App SDK Runtime package via the package manager so the version-check API can report
/// whether the runtime package or the self-carried binaries are in use.
/// </summary>
/// <remarks>
/// This type is only compiled into the Windows target of the library, where the
/// Microsoft.WindowsAppSDK.ML package and its projections are available. It intentionally does
/// not wrap any Windows App SDK ML API (such as <c>ExecutionProviderCatalog</c>) — consumers call
/// those directly.
/// </remarks>
internal sealed class WindowsMachineLearningPlatform : IMachineLearningPlatform
{
    /// <summary>
    /// Package family name prefix shared by all Windows App SDK Runtime packages, for example
    /// <c>Microsoft.WindowsAppRuntime.1.7_8wekyb3d8bbwe</c>.
    /// </summary>
    private const string WindowsAppRuntimePackageNamePrefix = "Microsoft.WindowsAppRuntime";

    /// <inheritdoc />
    public Version SelfContainedVersion => SelfContainedVersionProvider.Version;

    /// <inheritdoc />
    public RuntimePackageInfo? TryGetRuntimePackage()
    {
        try
        {
            var packageManager = new PackageManager();
            Package? runtimePackage = packageManager
                .FindPackagesForUser(string.Empty)
                .Where(static package => package.Id.FamilyName.StartsWith(
                    WindowsAppRuntimePackageNamePrefix, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(ToVersion)
                .FirstOrDefault();

            if (runtimePackage is null)
            {
                return null;
            }

            return new RuntimePackageInfo(runtimePackage.Id.FamilyName, ToVersion(runtimePackage));
        }
        catch (Exception)
        {
            // If we cannot query the package manager (for example due to insufficient
            // privileges), behave as though no runtime package is installed and fall back to
            // the self-carried binaries.
            return null;
        }
    }

    private static Version ToVersion(Package package)
    {
        PackageVersion version = package.Id.Version;
        return new Version(version.Major, version.Minor, version.Build, version.Revision);
    }
}
#endif
