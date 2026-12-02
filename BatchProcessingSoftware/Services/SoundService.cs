using System;
using System.IO;
using System.Media;

namespace BatchProcessingSoftware.Services;

public class SoundService
{
    private const string ConfirmDialogSoundFileName = "ConfirmDialogSound2.wav";
    private readonly SoundPlayer? _confirmDialogSound = CreatePlayer(ConfirmDialogSoundFileName);

    private static SoundPlayer? CreatePlayer(string fileName)
    {
        var soundPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", fileName);

        if (!File.Exists(soundPath) || !OperatingSystem.IsWindows()) return null;

        var player = new SoundPlayer(soundPath);

        try
        {
            player.Load();

            return player;
        }
        catch
        {
            return null;
        }
    }

    public void PlayConfirmSound()
    {
#pragma warning disable CA1416
        _confirmDialogSound?.Play();
#pragma warning restore CA1416
    }
}