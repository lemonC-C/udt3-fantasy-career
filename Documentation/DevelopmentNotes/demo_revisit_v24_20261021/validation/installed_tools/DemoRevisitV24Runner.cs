#if UNITY_EDITOR
using System;using System.IO;using UnityEditor;using UnityEngine;
namespace UDT3.EditorTools { public static class DemoRevisitV24Runner {
[Serializable] class Receipt {public bool passed,priorPassed,currentPassed;public string priorReport,currentReport,error;}
public static void Execute(){var r=new Receipt();try{r.currentPassed=DemoRevisitV24Audit.Run();r.currentReport=DemoRevisitV24Audit.LastReportPath;r.priorPassed=BaruchRevisitV23Audit.Run();r.priorReport=BaruchRevisitV23Audit.LastReportPath;r.passed=r.currentPassed&&r.priorPassed;}catch(Exception e){r.error=e.ToString();Debug.LogException(e);}finally{File.WriteAllText("N:/개인/0게임개발/UDT3/output/demo_revisit_v24_20261021/runner_result.json",JsonUtility.ToJson(r,true));EditorApplication.Exit(r.passed?0:1);}}
}}
#endif
