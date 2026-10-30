from pathlib import Path
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parent.parent
for name in ['Lydia', 'Davida', 'Phoebe', 'Yoanna']:
    files = sorted((root / 'generated' / name).glob('*.png'))
    contact = Image.new('RGB', (900, 1240), (232, 228, 222))
    draw = ImageDraw.Draw(contact)
    for index, source in enumerate(files):
        sprite = Image.open(source).convert('RGBA')
        sprite.thumbnail((292, 584), Image.Resampling.LANCZOS)
        left, top = (index % 3) * 300, (index // 3) * 620
        draw.text((left + 8, top + 8), source.name, fill=(22, 22, 22))
        contact.paste(sprite, (left + (300 - sprite.width) // 2, top + 28), sprite)
    contact.save(root / 'inspection' / f'{name}_generated_qa.jpg', quality=95)
