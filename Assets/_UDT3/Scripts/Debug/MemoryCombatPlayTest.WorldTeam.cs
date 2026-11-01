using UnityEngine;
using UDT3.Runtime;
using UDT3.UI;
namespace UDT3.DebugTools
{
    public sealed partial class MemoryCombatPlayTest
    {
        private WorldBattlePresentationInfo worldTeamInfo;
        public void ConfigureWorldTeam(WorldBattlePresentationInfo info){worldTeamInfo=info;}
        private void DrawWorldTeam()
        {
            if(worldTeamInfo==null)return;
            var stage=BattleEnemyStatus;
            float x=stage.x,y=stage.yMax+16,w=Mathf.Min(330,size.x*.30f);
            int rows=worldTeamInfo.TeamMembers?.Count??0;
            var panel=new Rect(x,y,w,54+rows*25);
            Panel(panel);
            FitLabel(new Rect(x+12,y+8,w-24,23),worldTeamInfo.PlayerTeamLabel,new GUIStyle(section){fontSize=15});
            for(int i=0;i<rows;i++)FitLabel(new Rect(x+12,y+36+i*25,w-24,24),worldTeamInfo.TeamMembers[i],new GUIStyle(small){fontSize=12});
        }
        private void DrawWorldOpposition(Rect enemy)
        {
            if(worldTeamInfo==null||worldTeamInfo.EnemyCount<2){DrawSprout(enemy,false,false);return;}
            int count=worldTeamInfo.EnemyCount;float side=enemy.width*.54f;
            for(int i=0;i<count;i++)
            {
                float dx=(i-(count-1)*.5f)*side*.66f;
                DrawSprout(new Rect(enemy.center.x+dx-side*.5f,enemy.y+(i%2)*16,side,enemy.height*.82f),true,false);
            }
        }
    }
}
