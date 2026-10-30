using System;
using UnityEngine;
namespace UDT3.Runtime {
 public static class DemoExperiencePolicy {
  [Serializable] public sealed class Settings { public bool demo=true, explorationAvailable=false; }
  private static Settings settings;
  private static string loadedProfile;
  public static Settings Current { get { if(settings==null || loadedProfile!=GameReleaseProfile.Id){loadedProfile=GameReleaseProfile.Id;settings=Load();} return settings; } }
  public static bool Enabled => Current.demo;
  public static bool ExplorationAvailable => !Enabled || Current.explorationAvailable;
  private static Settings Load(){var asset=Resources.Load<TextAsset>(GameReleaseProfile.PolicyResource);if(asset==null && GameReleaseProfile.IsFullAlpha)throw new InvalidOperationException("정식 알파 설정이 없습니다.");return asset==null?new Settings():JsonUtility.FromJson<Settings>(asset.text)??new Settings();}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reload(){settings=null;loadedProfile=null;}
 }
}
