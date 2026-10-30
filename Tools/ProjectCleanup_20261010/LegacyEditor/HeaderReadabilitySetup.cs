#if UNITY_EDITOR
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UDT3.UI;
namespace UDT3.EditorTools
{
    public static class HeaderReadabilitySetup
    {
        const float Scale=1920f/1120f;
        const string White="Assets/_UDT3/UI/Menu/White Rounded.png";
        public static void Execute()
        {
            RoutineDialogueAudit.RequireIsolated();
            foreach(var screen in new[]{GameFlowScreen.Title,GameFlowScreen.CharacterCreation,GameFlowScreen.Prologue,GameFlowScreen.Life})
            {
                var scene=EditorSceneManager.OpenScene(FlowSceneController.ScenePath(screen));
                var flow=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<FlowSceneController>(true)).First();
                foreach(var text in flow.GetComponentsInChildren<Text>(true))
                {
                    if(text.GetComponentInParent<TitleTextEntrance>()!=null)continue;
                    var c=text.GetComponentInParent<SceneUiControl>();
                    if(c!=null){int previous=c.generatedFontSize;text.fontSize=previous>28?previous:previous>=20 && previous<=22?24:28;c.generatedFontSize=text.fontSize;if(c.fontSizeOverride<=28)c.fontSizeOverride=0;}
                    else {if(text.fontSize<=20)text.fontSize=24;else if(text.fontSize<28)text.fontSize=28;}
                    text.resizeTextForBestFit=false;
                }
                foreach(var image in flow.GetComponentsInChildren<Image>(true))
                    if(image.GetComponent<SceneUiControl>()==null && image.color.r>.95f && image.color.g>.95f && image.color.b>.95f && image.color.a>0 && image.color.a<=.9f){var col=image.color;col.a=.9f;image.color=col;}
                if(screen==GameFlowScreen.Title){var slots=flow.GetComponentInChildren<TitleScreenView>(true).slotPanel;slots.heading.rectTransform.anchoredPosition=new Vector2(0,335);slots.feedback.rectTransform.anchoredPosition=new Vector2(0,-290);slots.feedback.rectTransform.sizeDelta=new Vector2(820,32);for(int i=0;i<slots.slots.Length;i++){var r=slots.slots[i].GetComponent<RectTransform>();r.anchoredPosition=new Vector2(0,215-i*86);r.sizeDelta=new Vector2(780,80);}}
                if(screen==GameFlowScreen.Life)
                {
                    var menu=flow.GetComponentInChildren<LifeMenuView>(true);menu.popupOpacity=.9f;
                    for(int i=0;i<menu.slotPanel.slots.Length;i++){var r=menu.slotPanel.slots[i].GetComponent<RectTransform>();r.anchoredPosition=new Vector2(0,190-i*84);r.sizeDelta=new Vector2(780,80);}
                    foreach(var renderer in flow.GetComponentsInChildren<SceneUiRenderer>(true).Where(x=>x.channel=="Life"))
                    {
                        renderer.BindAuthoredControls();
                        var nodes=renderer.GetComponentsInChildren<SceneUiControl>(true);
                        foreach(var group in nodes.Where(x=>x.key.Contains("/PageBody/Label/")).GroupBy(x=>x.group).ToArray())
                        {
                            var old=group.ToArray();string prefix=group.Key+"/PageBody/";
                            var date=old.FirstOrDefault(x=>x.key.EndsWith("/0"));string dateText=date?.label?.text ?? "1225년 3월";
                            var font=AssetDatabase.LoadAssetAtPath<GameTypography>("Assets/_UDT3/UI/GameTypography.asset").InterfaceFont;
                            float dateWidth=Mathf.Ceil(new GUIStyle{font=font,fontSize=45,wordWrap=false}.CalcSize(new GUIContent(dateText)).x)/Scale+10;
                            float w=((372f-16)/3)*.8f;
                            Panel(renderer,prefix+"Panel/0",group.Key,new Rect(24,15,dateWidth,54));Panel(renderer,prefix+"Panel/1",group.Key,new Rect((1120-w)*.5f,15,w,54));
                            Label(renderer,prefix+"Label/0",group.Key,prefix+"Panel/0",dateText,new Rect(4,0,dateWidth-8,54),45);
                            string heading=group.Key=="Life · Home"||group.Key=="Life · OnboardingHome"?"":old.FirstOrDefault(x=>x.key.EndsWith("/1"))?.label?.text ?? "";
                            Label(renderer,group.Key+"/PlayerNameHeader/Label/0",group.Key,prefix+"Panel/1","플레이어",new Rect(9,0,w-18,54),28);
                            var panels=nodes.Where(x=>x.group==group.Key && x.key.Contains("/DrawResourceHeader/Panel/")).OrderBy(x=>x.key).ToArray();
                            for(int i=0;i<panels.Length;i++)
                            {
                                float x=1120-82-(w*3+16)+i*(w+8);
                                var c=panels[i];c.positionOffset=c.sizeOffset=Vector2.zero;Panel(renderer,c.key,group.Key,new Rect(x,15,w,54));
                                for(int j=0;j<2;j++)Label(renderer,group.Key+"/DrawResourceHeader/Label/"+(i*2+j),group.Key,c.key,j==0?new[]{"기력","피로","소지 금액"}[i]:new[]{"100/100","0 · 양호","0 G"}[i],new Rect(9,j==0?4:27,w-18,j==0?20:23),j==0?24:28);
                            }
                        }
                    }
                    PrefabUtility.SaveAsPrefabAsset(menu.gameObject,"Assets/_UDT3/Prefabs/SceneUI/Life/Life Menu · 저장과 설정.prefab");
                }
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            Debug.Log("[UDT3] HEADER READABILITY SETUP PASS | White65 | Body28 | Auxiliary24 | BoxedDateAndName | ResourceWidth80Percent");
        }
        static void Panel(SceneUiRenderer renderer,string key,string group,Rect rect)
        {
            var c=renderer.Author(new SceneUiDescription{key=key,group=group,kind="Panel",position=new Vector2(rect.x,-rect.y)*Scale,size=rect.size*Scale,spritePath=White,color=new Color(1,1,1,.9f),sliced=true});
            c.spriteOverride=c.image.sprite;c.overrideImageColor=true;c.imageColor=new Color(1,1,1,.9f);c.positionOffset=c.sizeOffset=Vector2.zero;
        }
        static void Label(SceneUiRenderer renderer,string key,string group,string parent,string text,Rect rect,int size)
        {
            var c=renderer.Author(new SceneUiDescription{key=key,group=group,kind="Label",parentKey=parent,text=text,position=new Vector2(rect.x,-rect.y)*Scale,size=rect.size*Scale,fontSize=size,alignment=(int)TextAnchor.MiddleCenter,textColor=new Color(.15f,.2f,.19f)});
            c.fontSizeOverride=size;c.positionOffset=c.sizeOffset=Vector2.zero;
        }
    }
}
#endif
