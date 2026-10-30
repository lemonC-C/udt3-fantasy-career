#if UNITY_EDITOR
using System;using System.IO;using UnityEditor;using UnityEngine;
namespace UDT3.EditorTools { public static class BaruchRevisitV23Compile {
public static void Execute(){bool pass=Application.isBatchMode&&!EditorApplication.isPlaying&&Application.dataPath.Replace('\\','/')=="D:/Temp/UDT3TrustQuestAudit_20261020/Assets"&&Application.companyName=="UDT3_AutomatedAudit"&&Application.productName=="BaruchRevisitV2320261021";
const string path="N:/개인/0게임개발/UDT3/output/baruch_revisit_v23_20261021/validation/compile_result.txt";Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,"passed="+pass+"\nutc="+DateTime.UtcNow.ToString("o")+"\ncompany="+Application.companyName+"\nproduct="+Application.productName);Debug.Log("[V23 COMPILE] passed="+pass);EditorApplication.Exit(pass?0:1);}
}}
#endif
