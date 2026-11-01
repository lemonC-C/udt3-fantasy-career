#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UDT3.Core;
using UDT3.Runtime;
namespace UDT3.EditorTools
{
    public static class PrepolishJointWorkBuilder
    {
        public const string CatalogPath="Assets/_UDT3/Data/System/ActivityPlanCatalog.asset";
        // Root invokes on its isolated clone, then reviews/promotes only this catalog delta.
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            var catalog=AssetDatabase.LoadAssetAtPath<ActivityPlanCatalog>(CatalogPath);
            if(catalog==null)throw new InvalidOperationException("Activity catalog missing");
            var so=new SerializedObject(catalog);var cards=so.FindProperty("cards");
            foreach(string id in JointWorkPresentation.ActivityIds)
            {
                int index=-1;for(int n=0;n<cards.arraySize;n++)if(cards.GetArrayElementAtIndex(n).FindPropertyRelative("activityId").FindPropertyRelative("value").stringValue==id){index=n;break;}
                if(index<0){index=cards.arraySize;cards.InsertArrayElementAtIndex(index);}
                var c=cards.GetArrayElementAtIndex(index);
                Id(c,"activityId",id);Id(c,"modeId",JointWorkPresentation.ModeId);Id(c,"primaryStatId",JointWorkPresentation.PrimaryStatId);
                Id(c,"ownerNpcId",JointWorkPresentation.NpcIdFor(id));Id(c,"requiredEvidenceId","");
                Text(c,"displayName",JointWorkPresentation.TitleFor(id));Text(c,"primaryStatLabel","리더십");
                Text(c,"description",JointWorkPresentation.ExecutionFor(id));Text(c,"executionDescription",JointWorkPresentation.ExecutionFor(id));
                c.FindPropertyRelative("executionVariants").arraySize=0;
                c.FindPropertyRelative("primaryXp").intValue=12;c.FindPropertyRelative("familiarityGain").intValue=2;
                c.FindPropertyRelative("effectiveVisitsPerHalfMonth").intValue=0;
                c.FindPropertyRelative("requirementKind").enumValueIndex=(int)ActivityRequirementKind.TrustQuestStars;
                c.FindPropertyRelative("requiredTrustStars").intValue=1;c.FindPropertyRelative("requiredRelationStage").intValue=0;
                Text(c,"lockReason","신뢰 ★1 필요");Text(c,"unlockHint",WorldActorProfiles.Label(JointWorkPresentation.NpcIdFor(id))+"의 첫 신뢰 의뢰를 마치면 함께할 수 있습니다.");
                var rewards=c.FindPropertyRelative("secondaryXpRewards");rewards.arraySize=1;var reward=rewards.GetArrayElementAtIndex(0);
                string secondary=JointWorkPresentation.SecondaryStatIdFor(id);Id(reward,"statId",secondary);
                Text(reward,"statLabel",secondary=="STAT_INTUITION"?"예측":secondary=="STAT_CRAFT"?"재주":"지식");reward.FindPropertyRelative("xp").intValue=8;
                var result=c.FindPropertyRelative("resultDefinition");result.FindPropertyRelative("rule").enumValueIndex=(int)ActivityResultRule.SeededOccurrence;
                Text(result,"selectionKey","JOINT_"+id);result.FindPropertyRelative("occurrenceUpperBounds").arraySize=0;
                result.FindPropertyRelative("promotionStatThreshold").intValue=0;result.FindPropertyRelative("fatigueThresholds").arraySize=0;Text(result,"repeatText","");
                var bands=result.FindPropertyRelative("bands");bands.arraySize=1;var band=bands.GetArrayElementAtIndex(0);Text(band,"key","COMPLETE");
                var texts=band.FindPropertyRelative("texts");texts.arraySize=1;texts.GetArrayElementAtIndex(0).stringValue=JointWorkPresentation.CompletedFor(id);
            }
            so.ApplyModifiedPropertiesWithoutUndo();catalog.Validate();foreach(string id in JointWorkPresentation.ActivityIds)JointWorkPresentation.GrowthInput(catalog.FindCard(id)).Validate();
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();Debug.Log("PREPOLISH_JOINT_WORK_BUILD_PASS 3 additive cards");
        }
        static void Text(SerializedProperty root,string key,string value)=>root.FindPropertyRelative(key).stringValue=value;
        static void Id(SerializedProperty root,string key,string value)=>root.FindPropertyRelative(key).FindPropertyRelative("value").stringValue=value;
    }
}
#endif
