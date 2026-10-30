#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
namespace UDT3.EditorTools
{
    [InitializeOnLoad] public static class GameAspectRatioEditor
    {
        static GameAspectRatioEditor()
        {
            EditorApplication.delayCall+=Apply;
            EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.ExitingEditMode)Apply();};
        }
        [MenuItem("UDT3/화면/16:9 고정 화면 적용")]
        public static void Apply()
        {
            if(Application.isBatchMode||SessionState.GetBool("UDT3.AspectRatioAudit.AllowCustomGameView",false))return;
            var assembly=typeof(Editor).Assembly;var viewType=assembly.GetType("UnityEditor.GameView");
            var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
            var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            var instance=singleton.GetProperty("instance").GetValue(null);
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
            var activeGroup=sizesType.GetProperty("currentGroupType",flags)?.GetValue(instance)??Enum.ToObject(assembly.GetType("UnityEditor.GameViewSizeGroupType"),0);
            var group=sizesType.GetMethod("GetGroup").Invoke(instance,new[]{activeGroup});var groupType=group.GetType();
            int total=(int)groupType.GetMethod("GetTotalCount").Invoke(group,null),index=-1;
            for(int i=0;i<total;i++){
                var size=groupType.GetMethod("GetGameViewSize").Invoke(group,new object[]{i});var type=size.GetType();
                if((int)type.GetProperty("width").GetValue(size)==16&&(int)type.GetProperty("height").GetValue(size)==9){index=i;break;}
            }
            if(index<0){
                var size=Activator.CreateInstance(assembly.GetType("UnityEditor.GameViewSize"),new object[]{Enum.ToObject(assembly.GetType("UnityEditor.GameViewSizeType"),0),16,9,"UDT3 16:9"});
                groupType.GetMethod("AddCustomSize").Invoke(group,new[]{size});index=total;
            }
            foreach(var view in Resources.FindObjectsOfTypeAll(viewType))viewType.GetProperty("selectedSizeIndex",flags).SetValue(view,index);
        }
    }
}
#endif
