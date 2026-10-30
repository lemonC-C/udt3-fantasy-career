using UnityEngine;
namespace UDT3.DebugTools {
 public sealed partial class MemoryCombatPlayTest {
  private float BattleStatusWidth=>Mathf.Min(310,size.x*.35f)*.92f;
  private Rect BattleEnemyArt {get {float side=Mathf.Clamp(size.y*.35f,164,240);return new Rect(size.x-28-side-136,66,side,side);}}
  private Rect BattleThreatBadge=>new Rect(BattleEnemyArt.xMax-49,BattleEnemyArt.y+15,54,54);
  private Rect BattleEnemyStatus=>new Rect(28,76,BattleStatusWidth,80);
  private Rect BattlePlayerStatus=>new Rect(size.x-28-BattleStatusWidth,size.y-132,BattleStatusWidth,80);
  private Rect BattleEnemyAction {get {float x=BattleEnemyStatus.xMax+24,w=Mathf.Min(BattleStatusWidth+40,BattleEnemyArt.x-x-16);return new Rect(x-12,76,w+24,80);}}
  private Rect BattleAxisRect(int index){float width=Mathf.Min(690,size.x-Mathf.Min(310,size.x*.35f)*.8f-78),height=size.x<900?152:180,w=(width-8)/2*.85f,h=(height-8)/2;return new Rect(28+(index%2)*(w+8),size.y-52-height+(index/2)*(h+8),w,h);}
 }
}
