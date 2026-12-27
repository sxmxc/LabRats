using LabRats.Utils;
using ScheduleOne.AvatarFramework;
using ScheduleOne.DevUtilities;
using ScheduleOne.Effects;
using ScheduleOne.Product;
using ScheduleOne.VoiceOver;
using UnityEngine;

namespace LabRats;

internal static class ZombieAppearance
{
    private const string Label = Constants.Infected;
    private static readonly Color Skin = new Color32(117, 122, 92, 255);
    private static readonly Color Eyes = new Color32(159, 129, 129, 255);

    internal static void Set(ScheduleOne.AvatarFramework.Avatar avatar, VOEmitter? voice, bool infected, bool vanilla)
    {
        if (avatar != null && avatar.Effects != null)
        {
            Core.Guard("Zombie appearance unavailable", () =>
            {
                SetAvatar(avatar.Effects, infected, vanilla);
                var mirrors = avatar.Effects.MirrorEffectsTo;
                if (mirrors == null) return;
                for (int i = 0; i < mirrors.Length; i++)
                    if (mirrors[i] != null) SetAvatar(mirrors[i], infected, vanilla);
            });
        }
        if (voice != null && !vanilla)
            Core.Guard("Zombie voice unavailable", () => SetVoice(voice, infected));
    }

    private static void SetAvatar(AvatarEffects effects, bool infected, bool vanilla)
    {
        var avatar = effects.Avatar;
        if (avatar == null) return;
        // Native SetZombified uses a shared label and unconditionally resets both eyes.
        if (infected)
        {
            effects.SkinColorSmoother.AddOverride(Skin, 10, Label);
            avatar.EmotionManager.AddEmotionOverride("Zombie", Label, 0f, 10);
        }
        else
        {
            effects.SkinColorSmoother.RemoveOverride(Label);
            avatar.EmotionManager.RemoveEmotionOverride(Label);
        }
        if (vanilla || avatar.Eyes == null) return;
        SetEye(avatar.Eyes.LeftEye, infected);
        SetEye(avatar.Eyes.RightEye, infected);
    }

    private static void SetEye(Eye eye, bool infected)
    {
        if (eye == null) return;
        eye.SetPupilEnabled(!infected);
        // Respect product tint, Bright-Eyed and Electrifying until their own cleanup.
        if (infected && eye._eyeballColor == eye._defaultEyeballColor && eye._eyeballEmission == eye._defaultEyeballEmission)
            eye.SetEyeballColor(Eyes, 0.115f, false);
        else if (!infected && eye._eyeballColor == Eyes && eye._eyeballEmission == 0.115f)
            eye.ResetEyeballColor();
    }

    private static void SetVoice(VOEmitter voice, bool infected)
    {
        var catalog = NetworkSingleton<ProductManager>.Instance._allEffects;
        for (int i = 0; i < catalog.Length; i++)
        {
            var zombie = catalog[i] as Zombifying;
            if (zombie == null || zombie.zombieVODatabase == null) continue;
            if (infected)
            {
                if (voice._currentDatabase == voice._defaultDatabase)
                    voice.SetDatabase(zombie.zombieVODatabase, false);
                if (voice._runtimePitchMultiplier == 1f) voice.SetRuntimePitchMultiplier(0.5f);
            }
            else
            {
                if (voice._currentDatabase == zombie.zombieVODatabase) voice.ResetDatabase();
                if (voice._runtimePitchMultiplier == 0.5f) voice.SetRuntimePitchMultiplier(1f);
            }
            return;
        }
        throw new InvalidOperationException("Zombifying voice database missing from the active effect catalog.");
    }
}
