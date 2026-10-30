using System;
using UnityEngine;
namespace UDT3.Runtime {
 public static class DemoExperiencePolicy {
  [Serializable] public sealed class Settings { public bool demo=true, explorationAvailable=false; }
  private static Settings settings;
  public static Settings Current => settings ?? (settings=Load());
  public static bool Enabled => Current.demo;
  public static bool ExplorationAvailable => !Enabled || Current.explorationAvailable;
  private static Settings Load(){var asset=Resources.Load<TextAsset>("Demo/ExperiencePolicy");return asset==null?new Settings():JsonUtility.FromJson<Settings>(asset.text)??new Settings();}
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Reload(){settings=null;}
 }
}
