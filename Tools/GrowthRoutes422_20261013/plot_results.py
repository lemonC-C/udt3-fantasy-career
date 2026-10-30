"""Export standalone comparison figures with matplotlib."""
import json
import pathlib
import sys
sys.path.insert(0,'D:/CodexData/temp/udt-growth-plot-deps')
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.font_manager import FontProperties
import numpy as np

OUT=pathlib.Path(__file__).resolve().parent
font=FontProperties(fname=str(OUT.parents[1]/'Assets/_UDT3/UI/Fonts/에이투지체/에이투지체-4Regular.ttf'))
rs=json.loads((OUT/'representatives.json').read_text(encoding='utf-8'))
by_name={r['name']:r for r in rs}
selected=[('수련 집중 맨몸','맨몸 수련 집중'),('수련 2종 몸·발놀림','몸·발놀림 2종'),
    ('수련 2종 읽기·도안','읽기·도안 2종'),('수련 2종 매듭·도안','매듭·도안 2종'),
    ('수련 3종 지식·관찰·공감','지식·관찰·공감 3종'),('수련 7종 균등','7종 균등 수련'),
    ('수련 8능력 최저값 최적 분배','약한 능력 보완 수련'),('배우기 집중 체력','체력 배우기 집중'),
    ('배우기 집중 재주','재주 배우기 집중'),('배우기 2종 체력·기민','체력·기민 배우기'),
    ('배우기 8능력 균등','8능력 균등 배우기'),('수련:배움 1:1 체력 한 목표','체력 수련·배움 1:1'),
    ('수련:배움 3:1 수련7종·배움8능력','전체 능력 수련·배움 3:1'),
    ('자유 혼합 배움시도 25%','약한 능력 우선 자유 혼합')]
values=np.array([by_name[n]['values'] for n,_ in selected])
fig,ax=plt.subplots(figsize=(12,9))
im=ax.imshow(values,vmin=10,vmax=100,cmap='YlGnBu',aspect='auto')
labels=['체력','지식','기민','재주','관찰','공감','리더십','창의','예측']
ax.set_xticks(range(9),labels,fontproperties=font,fontsize=12)
ax.set_yticks(range(len(selected)),[label for _,label in selected],fontproperties=font,fontsize=11)
for i in range(len(selected)):
    for j in range(9):ax.text(j,i,str(values[i,j]),ha='center',va='center',fontsize=11,color='white' if values[i,j]>65 else '#17373d')
ax.set_title('4·2·2 개인수련 — 5년 말 능력치 비교',fontproperties=font,fontsize=19,pad=28)
ax.text(0,1.025,'시작 0G · 현행 비용/피로/초과 정책 · 해당 활동 해금 가정',fontproperties=font,transform=ax.transAxes,fontsize=10)
ax.set_xticks(np.arange(-.5,9,1),minor=True)
ax.set_yticks(np.arange(-.5,len(selected),1),minor=True)
ax.grid(which='minor',color='white',linewidth=1.5);ax.tick_params(which='minor',bottom=False,left=False)
fig.colorbar(im,ax=ax,shrink=.72,pad=.025)
fig.text(.04,.02,'수치 예측이며 본편 Play 검증이 아닙니다. 일하기 XP는 현재 구현된 재주에 누적됩니다.',fontproperties=font,fontsize=10)
fig.tight_layout(rect=(0,.04,1,.98))
fig.savefig(OUT/'route-comparison.png',dpi=150)
fig.savefig(OUT/'route-comparison.svg')
plt.close(fig)

fig,ax=plt.subplots(figsize=(10,5.5))
for name,label,color,idx in [('수련 집중 맨몸','맨몸 수련 집중','#61a793',0),
    ('수련:배움 1:1 체력 한 목표','체력 수련·배움 1:1','#6099cd',0),
    ('수련 7종 균등','균등 수련의 최고 능력: 창의','#c09b5e',7),
    ('배우기 집중 재주','재주 일하기·배우기 집중','#ad7ba8',3)]:
    r=by_name[name];points=[10]+[a['values'][idx] for a in r['annual']]
    ax.plot(range(6),points,label=label,color=color,marker='o',linewidth=2.5)
    ax.text(5.08,points[-1],str(points[-1]),color=color,va='center',fontsize=11)
ax.set_xticks(range(6),['시작','1년차 말','2년차 말','3년차 말','4년차 말','5년차 말'],fontproperties=font)
ax.set_ylim(8,105);ax.set_xlim(0,5.5)
ax.set_ylabel('능력치',fontproperties=font);ax.set_title('집중과 분산에 따른 연차별 성장',fontproperties=font,fontsize=18)
ax.grid(axis='y',alpha=.2);ax.legend(prop=font,loc='upper left')
fig.tight_layout();fig.savefig(OUT/'annual-growth.png',dpi=150);fig.savefig(OUT/'annual-growth.svg')
print('2 standalone PNG/SVG comparison figures exported')
