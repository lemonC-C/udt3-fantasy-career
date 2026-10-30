using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
namespace UDT3.UI {
    [DisallowMultipleComponent]
    public sealed class SceneFlowDirector : MonoBehaviour {
        public enum Effect { Wait, BlackCurtain, FadeGroup, SetActive, MoveGroup, ScaleGroup, TitleText }
        [Serializable] public sealed class Step {
            public string label="새 단계";
            public Effect effect;
            [Min(0)] public float seconds=.3f;
            public CanvasGroup[] groups=Array.Empty<CanvasGroup>();
            public GameObject[] objects=Array.Empty<GameObject>();
            [Range(0,1)] public float alpha=1;
            public bool active=true;
            public TitleTextEntrance textEffect;
            public bool continueWhileTextPlays;
            public Vector2 position;
            public Vector3 scale=Vector3.one;
            public AnimationCurve curve=AnimationCurve.EaseInOut(0,0,1,1);
        }
        [Serializable] public sealed class Route {
            public string label="다음 화면";
            public GameFlowScreen destination;
            public bool keepBackgroundAndMusic;
            [Min(0)] public float musicFadeOut=1;
            public Step[] steps=Array.Empty<Step>();
        }
        [Serializable] public sealed class LocalRoute {
            [InspectorName("전환 이름 · 호출할 때 사용")] public string name="화면 안 전환";
            [InspectorName("실행할 단계")] public Step[] steps=Array.Empty<Step>();
            [InspectorName("완료 후 실행 · 선택 사항")] public UnityEvent completed=new UnityEvent();
        }
        public string screenName;
        [TextArea] public string description;
        [Min(0)] public float musicDelay=1,musicFadeIn=1;
        public bool startBlack;
        public CanvasGroup[] initiallyHidden=Array.Empty<CanvasGroup>();
        public Step[] entrance=Array.Empty<Step>();
        public bool useSeamlessEntrance;
        public Step[] seamlessEntrance=Array.Empty<Step>();
        public bool advanceAfterEntrance;
        public GameFlowScreen entranceDestination;
        public Route[] routes=Array.Empty<Route>();
        public LocalRoute[] localRoutes=Array.Empty<LocalRoute>();
        public bool IsBusy {get;private set;}
        public bool EntranceFinished {get;private set;}
        public int CurrentStep {get;private set;}=-1;
        FlowSceneController flow;
        SceneFlowCurtain runtimeCurtain;
        void OnEnable(){if(Application.isPlaying)StartCoroutine(RecoverInterruptedEntrance());}
        IEnumerator RecoverInterruptedEntrance(){
            yield return null;
            var owner=flow!=null?flow:GetComponentInParent<FlowSceneController>();
            // Start owns the first entrance. A restored, already-ready controller
            // can outlive its coroutine after an Editor domain reload.
            if(owner!=null && owner.IsReady && !EntranceFinished && !IsBusy)Begin(owner);
        }
        static bool Finite(float n)=>!float.IsNaN(n)&&!float.IsInfinity(n);
        public static string Validate(Step[] steps) {
            if(steps==null)return "단계 목록이 없습니다.";
            for(int i=0;i<steps.Length;i++) {
                var s=steps[i];string at=$"{i+1}단계";
                if(s==null)return at+": 비어 있는 단계입니다.";
                if(!Finite(s.seconds)||s.seconds<0||!Finite(s.alpha)||s.alpha<0||s.alpha>1)return at+": 시간/투명도 값이 올바르지 않습니다.";
                if(!Enum.IsDefined(typeof(Effect),s.effect))return at+": 알 수 없는 효과입니다.";
                if(s.effect==Effect.FadeGroup||s.effect==Effect.MoveGroup||s.effect==Effect.ScaleGroup) {
                    if(s.groups==null||s.groups.Length==0||s.groups.Any(g=>g==null))return at+": 화면 묶음 대상을 연결하세요.";
                    if(s.groups.Distinct().Count()!=s.groups.Length)return at+": 같은 대상이 중복됩니다.";
                    if(s.effect!=Effect.FadeGroup&&s.groups.Any(g=>!(g.transform is RectTransform)))return at+": UI RectTransform 대상이 필요합니다.";
                }
                if(s.effect==Effect.SetActive&&(s.objects==null||s.objects.Length==0||s.objects.Any(o=>o==null)))return at+": 켜고 끌 대상을 연결하세요.";
                if(s.effect==Effect.TitleText&&(s.textEffect==null||s.textEffect.expeditionTitle==null||s.textEffect.gameTitle==null))return at+": 타이틀 글자 효과와 두 텍스트 대상을 연결하세요.";
                if(!Finite(s.position.x)||!Finite(s.position.y)||!Finite(s.scale.x)||!Finite(s.scale.y)||!Finite(s.scale.z))return at+": 위치/크기 값이 올바르지 않습니다.";
                if(s.curve==null||s.curve.length==0)return at+": 효과 곡선이 없습니다.";
                if(s.curve.keys.Any(k=>!Finite(k.time)||!Finite(k.value)))return at+": 효과 곡선에 잘못된 값이 있습니다.";
            }
            return null;
        }
        public string ValidationError() {
            if(!Finite(musicDelay)||musicDelay<0||!Finite(musicFadeIn)||musicFadeIn<0)return "음악 시간이 올바르지 않습니다.";
            string error=Validate(entrance);if(error!=null)return "화면 시작 · "+error;
            error=Validate(seamlessEntrance);if(error!=null)return "배경 유지 진입 · "+error;
            if(initiallyHidden==null||initiallyHidden.Any(g=>g==null))return "처음 숨길 화면 묶음 연결을 확인하세요.";
            if(routes==null||routes.Any(r=>r==null)||localRoutes==null||localRoutes.Any(r=>r==null))return "전환 목록에 빈 항목이 있습니다.";
            if(routes.GroupBy(r=>r.destination).Any(g=>g.Count()>1))return "같은 다음 씬에 대한 전환이 중복됩니다.";
            var owner=GetComponentInParent<FlowSceneController>();
            foreach(var route in routes){
                if(!Enum.IsDefined(typeof(GameFlowScreen),route.destination)||!Finite(route.musicFadeOut)||route.musicFadeOut<0)return "다음 씬 또는 음악 퇴장 시간이 올바르지 않습니다.";
                if(route.keepBackgroundAndMusic&&owner!=null&&!((owner.screen==GameFlowScreen.Title&&route.destination==GameFlowScreen.CharacterCreation)||(owner.screen==GameFlowScreen.CharacterCreation&&route.destination==GameFlowScreen.Title)))return "배경·음악 유지는 타이틀 ↔ 이름과 생일 사이에서 사용합니다. 다른 씬은 자체 배경과 음악을 사용합니다.";
            }
            if(localRoutes.GroupBy(r=>r.name).Any(g=>string.IsNullOrWhiteSpace(g.Key)||g.Count()>1))return "화면 안 전환 이름은 비어 있거나 중복될 수 없습니다.";
            foreach(var route in routes){error=Validate(route.steps);if(error!=null)return route.label+" · "+error;}
            foreach(var route in localRoutes){error=Validate(route.steps);if(error!=null)return route.name+" · "+error;}
            foreach(var s in entrance.Concat(seamlessEntrance).Concat(routes.SelectMany(r=>r.steps)).Concat(localRoutes.SelectMany(r=>r.steps)))
                if(s.effect==Effect.SetActive&&!s.active&&s.objects.Any(o=>transform.IsChildOf(o.transform)))return "전환 설정 자신이나 상위 오브젝트를 끄는 단계는 사용할 수 없습니다.";
            return null;
        }
        public void Prepare() {
            foreach(var text in (entrance??Array.Empty<Step>()).Where(s=>s!=null&&s.effect==Effect.TitleText&&s.textEffect!=null).Select(s=>s.textEffect).Distinct())
                text.PrepareForPlan(FlowSession.Get().seamlessSceneEntryPending);
            foreach(var group in initiallyHidden??Array.Empty<CanvasGroup>())if(group!=null){group.alpha=0;group.interactable=group.blocksRaycasts=false;}
            runtimeCurtain=SceneFlowCurtain.Get();
            if(startBlack&&!FlowSession.Get().seamlessSceneEntryPending)runtimeCurtain.Set(1);
        }
        public void Begin(FlowSceneController owner) {
            flow=owner;
            if(!Check())return;
            if(advanceAfterEntrance&&entranceDestination==owner.screen){Debug.LogError("[UDT3] 시작 후 목적지가 현재 씬과 같습니다.",this);return;}
            IsBusy=true;StartCoroutine(Enter());
        }
        bool Check(){string error=ValidationError();if(error==null)return true;Debug.LogError("[UDT3] 화면 전환 설정 오류 | "+screenName+" | "+error,this);return false;}
        IEnumerator Enter() {
            // Let the prepared curtain be submitted before the first timed step.
            // Scene-loading frame time must not consume the reveal before its first frame.
            yield return null;
            yield return Play(flow!=null&&flow.SeamlessEntry&&useSeamlessEntrance?seamlessEntrance:entrance);
            EntranceFinished=true;
            if(advanceAfterEntrance&&flow!=null)flow.Navigate(entranceDestination);
        }
        public bool TryExit(GameFlowScreen next,Action<bool> completed) {
            if(IsBusy||!Check())return false;
            var route=routes.FirstOrDefault(r=>r.destination==next);
            if(route==null){Debug.LogError("[UDT3] 다음 씬 전환 연결이 없습니다: "+next,this);return false;}
            IsBusy=true;StartCoroutine(Exit(route,completed));return true;
        }
        IEnumerator Exit(Route route,Action<bool> completed){
            var music=FlowSession.Get();
            if(!route.keepBackgroundAndMusic)music.BeginSceneTransition(route.musicFadeOut);
            yield return Play(route.steps);
            // A new scene prepares its own music. Do not let it truncate this exit fade.
            if(!route.keepBackgroundAndMusic){
                IsBusy=true;
                runtimeCurtain.Block(true);
                while(music.IsSceneMusicFadingOut)yield return null;
                runtimeCurtain.Block(false);
                IsBusy=false;
            }
            completed?.Invoke(route.keepBackgroundAndMusic);
        }
        public float MusicExitSeconds(GameFlowScreen next)=>routes.FirstOrDefault(r=>r.destination==next)?.musicFadeOut??0;
        public void PlayLocal(string routeName) {
            if(IsBusy||!Check())return;
            var route=localRoutes.FirstOrDefault(r=>r.name==routeName);
            if(route==null){Debug.LogError("[UDT3] 화면 안 전환을 찾지 못했습니다: "+routeName,this);return;}
            IsBusy=true;StartCoroutine(Local(route));
        }
        IEnumerator Local(LocalRoute route){yield return Play(route.steps);route.completed?.Invoke();}
        public bool HasLocalRoute(string routeName)=>localRoutes.Any(r=>r!=null&&r.name==routeName);
        public IEnumerator PlayLocalAndWait(string routeName){
            if(IsBusy||!Check())yield break;
            var route=localRoutes.FirstOrDefault(r=>r.name==routeName);
            if(route==null){Debug.LogError("[UDT3] 화면 안 전환을 찾지 못했습니다: "+routeName,this);yield break;}
            yield return Play(route.steps);route.completed?.Invoke();
        }
        public IEnumerator Play(Step[] steps) {
            string error=Validate(steps);if(error!=null){Debug.LogError(error,this);yield break;}
            IsBusy=true;var curtain=runtimeCurtain=SceneFlowCurtain.Get();curtain.Block(true);
            for(int i=0;i<steps.Length;i++) {
                CurrentStep=i;var s=steps[i];
                if(s.effect==Effect.Wait){if(s.seconds>0)yield return new WaitForSecondsRealtime(s.seconds);}
                else if(s.effect==Effect.BlackCurtain)yield return curtain.Fade(s.alpha,s.seconds,s.curve);
                else if(s.effect==Effect.SetActive){foreach(var target in s.objects)target.SetActive(s.active);}
                else if(s.effect==Effect.TitleText){if(s.continueWhileTextPlays){s.textEffect.StartCoroutine(s.textEffect.PlayText());if(s.seconds>0)yield return new WaitForSecondsRealtime(s.seconds);}else yield return s.textEffect.PlayText();}
                else {
                    var fromAlpha=s.groups.Select(g=>g.alpha).ToArray();
                    var fromPosition=s.groups.Select(g=>g.transform is RectTransform r?r.anchoredPosition:Vector2.zero).ToArray();
                    var fromScale=s.groups.Select(g=>g.transform.localScale).ToArray();
                    float elapsed=0;
                    while(true){
                        float t=s.seconds<=0?1:Mathf.Clamp01(elapsed/s.seconds);float eased=Mathf.Clamp01(s.curve.Evaluate(t));
                        for(int g=0;g<s.groups.Length;g++) {
                            var group=s.groups[g];
                            if(s.effect==Effect.FadeGroup){group.alpha=Mathf.Lerp(fromAlpha[g],s.alpha,eased);group.interactable=group.blocksRaycasts=false;}
                            if(s.effect==Effect.MoveGroup)((RectTransform)group.transform).anchoredPosition=Vector2.Lerp(fromPosition[g],s.position,eased);
                            if(s.effect==Effect.ScaleGroup)group.transform.localScale=Vector3.Lerp(fromScale[g],s.scale,eased);
                        }
                        if(t>=1)break;elapsed+=Time.unscaledDeltaTime;yield return null;
                    }
                    if(s.effect==Effect.FadeGroup)foreach(var group in s.groups){group.alpha=s.alpha;group.interactable=group.blocksRaycasts=s.alpha>0;}
                }
                curtain.Block(true);
            }
            CurrentStep=-1;IsBusy=false;curtain.Block(false);
        }
        void OnDisable(){bool interrupted=IsBusy;StopAllCoroutines();IsBusy=false;CurrentStep=-1;if(runtimeCurtain!=null){if(interrupted)runtimeCurtain.Cancel();else runtimeCurtain.Block(false);}}
        public void ReplayEntrance() {
            if(!Application.isPlaying||IsBusy||!Check())return;
            Prepare();StartCoroutine(Replay());
        }
        IEnumerator Replay(){yield return Play(entrance);EntranceFinished=true;}
    }
}
