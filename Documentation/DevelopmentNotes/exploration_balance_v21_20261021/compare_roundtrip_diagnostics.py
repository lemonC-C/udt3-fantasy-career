"""Read only mirrored, owned v21 audit evidence. Never opens persistentDataPath.
Produces exact JSON/Decimal semantic differences; no tolerance or PASS conversion.
"""
import argparse, decimal, hashlib, json, pathlib, struct, sys

ROOT=pathlib.Path(__file__).resolve().parent

def bounded(path):
    result=pathlib.Path(path).resolve()
    if result!=ROOT and ROOT not in result.parents: raise ValueError("Input/output must remain inside v21 output")
    return result

def sha(raw): return hashlib.sha256(raw).hexdigest()

def json_value(value):
    if isinstance(value,decimal.Decimal): return {"decimal":str(value),"float64_bits":struct.pack(">d",float(value)).hex()}
    return value

def differences(before,after,path="$",result=None):
    if result is None: result=[]
    if isinstance(before,dict) and isinstance(after,dict):
        for key in sorted(set(before)|set(after)):
            if key not in before or key not in after: result.append(dict(path=path+"."+key,kind="missing_member",before=key in before,after=key in after))
            else: differences(before[key],after[key],path+"."+key,result)
    elif isinstance(before,list) and isinstance(after,list):
        if len(before)!=len(after): result.append(dict(path=path,kind="array_length",before=len(before),after=len(after)))
        for index,(left,right) in enumerate(zip(before,after)): differences(left,right,path+"["+str(index)+"]",result)
    elif type(before) is not type(after) or before!=after:
        item=dict(path=path,kind="value",before=json_value(before),after=json_value(after))
        if isinstance(before,(decimal.Decimal,int)) and not isinstance(before,bool) and isinstance(after,(decimal.Decimal,int)) and not isinstance(after,bool):
            item["absolute_decimal_difference"]=str(abs(decimal.Decimal(before)-decimal.Decimal(after)))
            item["float64_ulp_distance"]=abs(struct.unpack(">Q",struct.pack(">d",float(before)))[0]-struct.unpack(">Q",struct.pack(">d",float(after)))[0])
        result.append(item)
    return result

def main():
    parser=argparse.ArgumentParser();parser.add_argument("--metadata",required=True);parser.add_argument("--output",required=True);args=parser.parse_args()
    metadata_path=bounded(args.metadata);target=bounded(args.output)
    if target.exists(): raise FileExistsError("Do not overwrite prior diagnostic findings")
    metadata=json.loads(metadata_path.read_text(encoding="utf-8-sig"))
    if metadata.get("company")!="UDT3_AutomatedAudit" or metadata.get("product")!="ExplorationBalanceV2120261021" or metadata.get("project","").replace("\\","/").rstrip("/")!="D:/Temp/UDT3TrustQuestAudit_20261020":
        raise ValueError("Unexpected diagnostic provenance")
    stem=metadata_path.name.removesuffix(".meta.json")
    before_path=bounded(metadata_path.parent/(stem+".before.json"));after_path=bounded(metadata_path.parent/(stem+".after.json"))
    before_bytes=before_path.read_bytes();after_bytes=after_path.read_bytes()
    if sha(before_bytes)!=metadata["originalSha256"] or sha(after_bytes)!=metadata["copiedSha256"]: raise ValueError("Raw evidence hash differs from emitting audit metadata")
    before=json.loads(before_bytes.decode("utf-8-sig"),parse_float=decimal.Decimal);after=json.loads(after_bytes.decode("utf-8-sig"),parse_float=decimal.Decimal)
    if not before.get("runId","").startswith("OWNED_V21_") or after.get("runId")!=before.get("runId"): raise ValueError("Undeclared run fixture")
    diff=differences(before,after)
    e0=before.get("explorationProgress",{});e1=after.get("explorationProgress",{})
    keygroups={"rng":("rngState",),"battle_definition":("definitionJson",),"decisions":("combatDecisions","combatAwaitingAdvance"),
        "source_coordinates":("runId","halfMonthOffset","slotIndex","regionId","resourceId","resourceName","unit"),
        "exact_integer_counters":("schemaVersion","totalHours","movedTiles","maximumMargin","marginTenths","collectedGrassTotal","collectedQuantity","campCount","encounters","phase","lastOutcome"),
        "means_and_bases":("execution","insight","connection","combatBases")}
    invariants={group:all(e0.get(key)==e1.get(key) for key in keys) for group,keys in keygroups.items()}
    invariants.update(profile=before.get("progressionProfileId")==after.get("progressionProfileId") and before.get("progressionDefinitionHash")==after.get("progressionDefinitionHash"),
        run_seed=before.get("runSeed")==after.get("runSeed"),life_and_receipts=before.get("lifeProgress")==after.get("lifeProgress"),
        player=before.get("playerState")==after.get("playerState"),trust_inventory=before.get("trustQuests")==after.get("trustQuests"),cards=before.get("memoryCards")==after.get("memoryCards"))
    report={"status":"EXACT_DIFFERENCES_RECORDED_ORIGINAL_ASSERTION_NOT_RELAXED","metadata":str(metadata_path),"metadata_sha256":sha(metadata_path.read_bytes()),
        "before":{"path":str(before_path),"sha256":sha(before_bytes)},"after":{"path":str(after_path),"sha256":sha(after_bytes)},
        "vector":metadata.get("vector"),"observed_vector_count":metadata.get("observedVectorCount"),"differences":diff,"invariants":invariants,
        "runtime_and_standalone_probe":{key:metadata.get(key) for key in ("elapsedOriginalR","elapsedCopiedR","elapsedOriginalBits","elapsedCopiedBits","doubleProbeJson","doubleProbeCopiedJson","doubleProbeRestoredR","doubleProbeRestoredBits")},
        "limitations":"This records one failed round trip; it does not prove resumed progression equivalence or all100 vectors. No production change, tolerance, original-save access or automatic PASS conversion."}
    target.parent.mkdir(parents=True,exist_ok=True);target.write_text(json.dumps(report,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print(json.dumps({"report":str(target),"differences":diff,"invariants":invariants},ensure_ascii=False,indent=2))

if __name__=="__main__":
    sys.stdout.reconfigure(encoding="utf-8");main()
