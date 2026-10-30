using System;
using System.Collections.Generic;
using UDT3.Core;
using UDT3.State;
using UDT3.ExplorationPreview;

namespace UDT3.Runtime
{
    public sealed class ExplorationMaterialDefinition
    {
        public string Id { get; }
        public string Name { get; }
        public string Unit { get; }
        public string Region { get; }
        public ExplorationMaterialDefinition(string id, string name, string unit, string region)
        { Id=id; Name=name; Unit=unit; Region=region; }
    }

    /// <summary>Location loot only; adding an item does not create an NPC quest or reward.</summary>
    public static class ExplorationMaterialDrops
    {
        public const double QuestPriority = .60;
        private static readonly ExplorationMaterialDefinition Dry = new ExplorationMaterialDefinition(TrustQuestDefinitions.SoftDryGrassId,"부드러운 마른풀","묶음","W1");
        private static readonly ExplorationMaterialDefinition Tough = new ExplorationMaterialDefinition(TrustQuestDefinitions.ToughGrassStalksId,"질긴 풀줄기","묶음","S1");
        private static readonly ExplorationMaterialDefinition Mint = new ExplorationMaterialDefinition(TrustQuestDefinitions.WildMintLeafId,"들박하 잎","장","E2");
        private static readonly ExplorationMaterialDefinition Feather = new ExplorationMaterialDefinition(TrustQuestDefinitions.LargeFeatherId,"온전한 큰 깃털","개","E2");
        private static readonly ExplorationMaterialDefinition Straw = new ExplorationMaterialDefinition(TrustQuestDefinitions.PackingStrawId,"짚풀","묶음","E2");
        private static readonly ExplorationMaterialDefinition Resin = new ExplorationMaterialDefinition(TrustQuestDefinitions.ResinLumpsId,"송진 덩이","개","E2");
        private static readonly ExplorationMaterialDefinition Fiber = new ExplorationMaterialDefinition(TrustQuestDefinitions.ThickFiberStalksId,"두꺼운 섬유줄기","묶음","S2");
        private static readonly ExplorationMaterialDefinition DryVineStems=new ExplorationMaterialDefinition(TrustQuestDefinitions.DryVineStemsId,"물건 포장용 마른 덩굴줄기","가닥","E2");
        private static readonly ExplorationMaterialDefinition WildBerriesBasket=new ExplorationMaterialDefinition(TrustQuestDefinitions.WildBerriesBasketId,"산딸기","작은 바구니 분량","E2");
        private static readonly ExplorationMaterialDefinition VineBarkFiber=new ExplorationMaterialDefinition(TrustQuestDefinitions.VineBarkFiberId,"질긴 덩굴 껍질 섬유","묶음","E2");
        private static readonly ExplorationMaterialDefinition ArrowPracticeBranches=new ExplorationMaterialDefinition(TrustQuestDefinitions.ArrowPracticeBranchesId,"화살대 연습용 곧은 마른 가지","개","E2");
        private static readonly ExplorationMaterialDefinition HardFruitShells=new ExplorationMaterialDefinition(TrustQuestDefinitions.HardFruitShellsId,"마른 단단한 열매껍질","개","E2");
        private static readonly ExplorationMaterialDefinition CattailFluff=new ExplorationMaterialDefinition(TrustQuestDefinitions.CattailFluffId,"부들 꽃솜","묶음","E3");
        private static readonly ExplorationMaterialDefinition StraightBranches=new ExplorationMaterialDefinition(TrustQuestDefinitions.StraightBranchesId,"곧은 나뭇가지","개","W2");
        private static readonly ExplorationMaterialDefinition DryWangolStems=new ExplorationMaterialDefinition(TrustQuestDefinitions.DryWangolStemsId,"마른 왕골 줄기","대","E3");
        private static readonly ExplorationMaterialDefinition StraightReedStems=new ExplorationMaterialDefinition(TrustQuestDefinitions.StraightReedStemsId,"곧은 갈대","대","E3");
        private static readonly ExplorationMaterialDefinition GrindingStoneOre=new ExplorationMaterialDefinition(TrustQuestDefinitions.GrindingStoneOreId,"연마석 원석","개","S2");
        private static readonly ExplorationMaterialDefinition RoundedStones=new ExplorationMaterialDefinition(TrustQuestDefinitions.RoundedStonesId,"둥근 돌","개","S2");
        private static readonly ExplorationMaterialDefinition FlintSamples=new ExplorationMaterialDefinition(TrustQuestDefinitions.FlintSamplesId,"부싯돌 견본","개","S2");
        private static readonly ExplorationMaterialDefinition CoarseSaltCrystals=new ExplorationMaterialDefinition(TrustQuestDefinitions.CoarseSaltCrystalsId,"거래 견본용 굵은 소금 결정","덩이","S3");
        private static readonly ExplorationMaterialDefinition EmptySeashells=new ExplorationMaterialDefinition(TrustQuestDefinitions.EmptySeashellsId,"온전한 빈 조개껍데기","개","S3");
        private static readonly ExplorationMaterialDefinition Mica=new ExplorationMaterialDefinition(TrustQuestDefinitions.TransparentMicaId,"얇고 투명한 운모 조각","개","N1");
        private static readonly ExplorationMaterialDefinition IronSand=new ExplorationMaterialDefinition(TrustQuestDefinitions.IronSandId,"철모래","주머니","S3");
        private static readonly ExplorationMaterialDefinition[] Evening={Mica};
        private static readonly ExplorationMaterialDefinition[] Seaside={CoarseSaltCrystals,EmptySeashells,IronSand};
        private static readonly ExplorationMaterialDefinition[] Lakeside={CattailFluff,DryWangolStems,StraightReedStems}, WesternForest={StraightBranches};
        private static readonly ExplorationMaterialDefinition[] Eastern = { Mint, Feather, Straw };
        private static readonly ExplorationMaterialDefinition[] Western = { Dry }, Southern = { Tough }, Forest = { Resin, DryVineStems, WildBerriesBasket, VineBarkFiber, ArrowPracticeBranches, HardFruitShells }, Desert = { Fiber, GrindingStoneOre, RoundedStones, FlintSamples }, Empty = {};
        // With the reference rest/battle policy, one day contains 18.4h walking.
        // 1.5 finds/day => one find per 18.4/1.5 eligible walking hours.
        public const double MeanMovingHoursBetweenDiscoveries = 18.4 / 1.5;
        public static double Probability(double insight,double tileHours=.4)
        {
            if(double.IsNaN(tileHours)||double.IsInfinity(tileHours)||tileHours<=0)
                throw new ArgumentOutOfRangeException(nameof(tileHours));
            double growth=Math.Max(1,Math.Min(4.6,1+.04*(insight-10)));
            return Math.Min(1,tileHours/MeanMovingHoursBetweenDiscoveries*growth);
        }
        public static IReadOnlyList<ExplorationMaterialDefinition> Pool(PreviewMapId field)
        {
            switch(field)
            {
                case PreviewMapId.EastPasture: case PreviewMapId.SoutheastPastureEasy: return Eastern;
                case PreviewMapId.WestPasture: case PreviewMapId.SouthwestPassage: return Western;
                case PreviewMapId.SouthPasture: return Southern;
                case PreviewMapId.EastForestEasy: case PreviewMapId.SoutheastForestEasy: case PreviewMapId.SoutheastInnerForestEasy: return Forest;
                case PreviewMapId.Wilderness: return Desert;
                case PreviewMapId.Lake: return Lakeside;
                case PreviewMapId.DividedSea: return Seaside;
                case PreviewMapId.EveningStarPath: return Evening;
                case PreviewMapId.SouthwestForestMedium: case PreviewMapId.SouthwestOuterForestMedium:
                case PreviewMapId.SouthwestInnerForestMedium: return WesternForest;
                default: return Empty;
            }
        }
        public static ExplorationMaterialDefinition Find(string id)
        {
            foreach(var item in new[]{Dry,Tough,Mint,Feather,Straw,Resin,Fiber,DryVineStems,WildBerriesBasket,VineBarkFiber,ArrowPracticeBranches,HardFruitShells,CattailFluff,StraightBranches,DryWangolStems,StraightReedStems,GrindingStoneOre,RoundedStones,FlintSamples,CoarseSaltCrystals,EmptySeashells,Mica,IronSand}) if(item.Id==id)return item;
            return null;
        }
        public static int Missing(RunState run, string resourceId)
        {
            if(run?.TrustQuests==null)return 0;
            int required=0;
            foreach(var quest in TrustQuestDefinitions.All)
                if(quest.ResourceId==resourceId && run.TrustQuests.IsAvailable(quest.QuestId)) required+=quest.Quantity;
            return Math.Max(0,required-run.TrustQuests.GetQuantity(resourceId));
        }
        // Rolls are supplied by the outing's persisted RNG; no global Unity random state.
        public static ExplorationMaterialDefinition Select(RunState run, PreviewMapId field, double priorityRoll, double itemRoll)
        {
            var pool=Pool(field);if(pool.Count==0)return null;
            if(priorityRoll<0 || priorityRoll>=1 || itemRoll<0 || itemRoll>=1)throw new ArgumentOutOfRangeException(nameof(itemRoll));
            int total=0;foreach(var item in pool)total+=Missing(run,item.Id);
            if(total>0 && priorityRoll<QuestPriority)
            {
                double target=itemRoll*total;
                foreach(var item in pool){target-=Missing(run,item.Id);if(target<0)return item;}
            }
            return pool[Math.Min(pool.Count-1,(int)(itemRoll*pool.Count))];
        }
    }
}
