using System.Text;

namespace Atchmo_decrypt;

public static class Decrypter
{
    private const string Password = "vr3algorithm";
    private const string WorkingDirectory = "D:\\games\\steam\\steamapps\\common\\Atchmo\\Atchmo_Data\\StreamingAssets\\aa\\StandaloneWindows64";
    // private const string InputPath = "D:\\games\\steam\\steamapps\\common\\Atchmo\\Atchmo_Data\\StreamingAssets\\aa\\StandaloneWindows64\\assetbundlegroup_common_assets_all_06a2bfa16dfd879edb19cecbe27e717f.bundle";
    // private const string OutputDirectory = "D:\\games\\steam\\steamapps\\common\\Atchmo\\Atchmo_Data\\StreamingAssets\\aa\\StandaloneWindows64";

    public static void Main(string[] args)
    {
        DecryptAndSaveAssetBundle();
    }

    private static void DecryptAndSaveAssetBundle()
    {
        const string inputPath = WorkingDirectory + "\\" +"assetbundlegroup_common_assets_all_ac3da9af2c5c1de276d00b351112d40e.bundle";
        var fileName = Path.GetFileNameWithoutExtension(inputPath);
        var outputFilePath = WorkingDirectory + "\\decrypted_" + fileName + ".bundle";
        using FileStream fileStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        using SeekableAesStream seekableAesStream = new SeekableAesStream(fileStream, Password, Encoding.UTF8.GetBytes(Path.GetFileNameWithoutExtension(inputPath)));
        using (FileStream outputStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
        {
            seekableAesStream.CopyTo(outputStream);
        }
        Console.WriteLine($"Asset bundle saved to: {outputFilePath}");
    }
}