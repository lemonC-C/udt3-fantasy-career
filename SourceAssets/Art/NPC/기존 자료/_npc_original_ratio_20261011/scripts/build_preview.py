"""Prepare a System.Drawing full-canvas preview tool. No Python bitmap editing."""
from pathlib import Path
root=Path(r'N:\개인\0게임개발\UDT3\Art\NPC')
s=(root/'_npc_work_20261011/scripts/preview_uniform_v2.ps1').read_text(encoding='utf-8-sig')
s=s.replace('NpcUniformV2Preview','NpcOriginalRatioPreview')
s=s.replace('[string]$OutputRoot', '[string]$OutputRoot, [switch]$NormalsOnly',1)
new='''        public static string RunNormals(string root) {
            string[] names=CharacterOrder();
            string[] paths=new string[names.Length];
            for (int i=0;i<names.Length;i++) paths[i]=Path.Combine(root,names[i],names[i]+"_01_Normal.png");
            string dest=Path.Combine(root,"Previews"); Directory.CreateDirectory(dest);
            foreach(bool dark in new bool[]{false,true})
                Sheet(paths,names,7,Path.Combine(dest,"All_Normal_"+(dark?"Dark":"Light")+".jpg"),dark);
            return "Normal previews ready: "+dest;
        }
'''
s=s.replace('        public static string Run(string root)',new+'        public static string Run(string root)')
s=s.replace('[UDT3.NpcOriginalRatioPreview.Engine]::Run($previewOutputDirectory)',
'''if ($NormalsOnly) { [UDT3.NpcOriginalRatioPreview.Engine]::RunNormals($previewOutputDirectory) }
else { [UDT3.NpcOriginalRatioPreview.Engine]::Run($previewOutputDirectory) }''')
(root/'_npc_original_ratio_20261011/scripts/preview_original_ratio.ps1').write_text(s,encoding='utf-8-sig')
print('Preview tool prepared')
