from pathlib import Path
from PIL import Image, ImageDraw
from collections import deque
import json

work = Path(__file__).resolve().parent.parent
sources = [work / 'source' / 'Martha' / 'Martha_01_Sheet.png', work / 'source' / 'Rhoda' / 'Rhoda_01_Sheet.png', work / 'source' / 'Rhoda' / 'Rhoda_02_Sheet.png']
report = {}
for source in sources:
    im = Image.open(source).convert('RGBA')
    width, height = im.size
    alpha = im.getchannel('A').tobytes()
    item = {'size': list(im.size), 'components': {}}
    for threshold in [128, 32, 8]:
        mask = bytearray(1 if value >= threshold else 0 for value in alpha)
        components = []
        for start, value in enumerate(mask):
            if value == 0:
                continue
            mask[start] = 0
            queue = deque([start])
            area = 0
            min_x, min_y, max_x, max_y = width, height, 0, 0
            while queue:
                index = queue.popleft()
                y, x = divmod(index, width)
                area += 1
                min_x, max_x = min(min_x, x), max(max_x, x)
                min_y, max_y = min(min_y, y), max(max_y, y)
                for dy in [-1, 0, 1]:
                    ny = y + dy
                    if ny < 0 or ny >= height:
                        continue
                    for dx in [-1, 0, 1]:
                        if dx == 0 and dy == 0:
                            continue
                        nx = x + dx
                        if nx < 0 or nx >= width:
                            continue
                        neighbour = ny * width + nx
                        if mask[neighbour]:
                            mask[neighbour] = 0
                            queue.append(neighbour)
            if area >= 100:
                components.append({'area': area, 'bbox': [min_x, min_y, max_x + 1, max_y + 1]})
        item['components'][str(threshold)] = sorted(components, key=lambda c: -c['area'])[:10]
    row_counts = [sum(value >= 32 for value in alpha[y * width:(y + 1) * width]) for y in range(height)]
    item['row_valleys_720_820'] = [(y, row_counts[y]) for y in range(720, 820) if row_counts[y] < 40]
    report[source.name] = item
    backing = Image.new('RGBA', im.size, (235, 232, 225, 255))
    backing.alpha_composite(im)
    preview = backing.convert('RGB')
    draw = ImageDraw.Draw(preview)
    for x in [341, 683]:
        draw.line((x, 0, x, height), fill=(0, 160, 210), width=2)
    draw.line((0, 768, width, 768), fill=(0, 160, 210), width=2)
    preview.save(work / 'inspection' / (source.stem + '_grid_inspection.jpg'), quality=95)
print(json.dumps(report, indent=2))
(work / 'inspection' / 'source_sheet_components.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
