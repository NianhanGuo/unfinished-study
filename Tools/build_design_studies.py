"""Original studio studies, generated as print artwork, not gameplay screenshots.
Rebuild with Pillow. No downloaded or generative-image assets are used.
"""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont
import random

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'Assets/Study/Resources/DesignPrints'
OUT.mkdir(parents=True, exist_ok=True)
font = '/System/Library/Fonts/Supplemental/Arial.ttf'
for variant in range(6):
    rng = random.Random(320 + variant)
    im = Image.new('RGB', (512, 768), (218, 210, 190))
    px = im.load()
    for y in range(768):
        for x in range(512):
            n = rng.randrange(-3, 4)
            px[x, y] = (218+n, 210+n, 190+n)
    d = ImageDraw.Draw(im)
    ink, faint, red = (46, 60, 62), (158, 158, 143), (143, 57, 39)
    title = ['FORM / VOID', 'SPATIAL STUDY', 'FOLD / REPEAT', 'THRESHOLD', 'LIGHT / MASS', 'STRUCTURE'][variant]
    d.text((34, 28), f'FOUNDATION DESIGN     /     STUDY {variant+1:02}', fill=ink, font=ImageFont.truetype(font, 12))
    d.text((34, 61), title, fill=ink, font=ImageFont.truetype(font, 28))
    d.line((34, 105, 478, 105), fill=ink, width=2)
    # Axonometric massing model and construction guides.
    def iso(x, y, z): return (256+(x-y)*36, 385+(x+y)*18-z*36)
    for n in range(-4, 5):
        d.line([iso(n,-4,0), iso(n,4,0)], fill=faint)
        d.line([iso(-4,n,0), iso(4,n,0)], fill=faint)
    for i in range(4):
        x, y, h = i-2, (i+variant)%3-1, 1+(i+variant)%4
        pts = [iso(x,y,0), iso(x+1,y,0), iso(x+1,y+1,0), iso(x,y+1,0)]
        top = [iso(x,y,h), iso(x+1,y,h), iso(x+1,y+1,h), iso(x,y+1,h)]
        d.polygon([pts[1],pts[2],top[2],top[1]],fill=(143,153,147),outline=ink)
        d.polygon([pts[2],pts[3],top[3],top[2]],fill=(186,187,169),outline=ink)
        d.polygon(top,fill=(234,227,204),outline=ink)
        d.line(top+[top[0]],fill=ink,width=2)
    # Plans / elevations, dimension ticks and a red critique gesture.
    for i in range(3):
        x = 40+i*153
        d.text((x, 528), ['PLAN','ELEVATION','SECTION'][i],fill=ink,font=ImageFont.truetype(font,11))
        for j in range(4):
            h = 20+((j+i+variant)%4)*12
            d.rectangle((x+j*26, 621-h, x+j*26+20, 621),outline=ink,width=2)
        d.line((x,640,x+110,640),fill=faint)
        for xx in [x,x+110]: d.line((xx-3,644,xx+3,636),fill=ink)
    d.arc((130,181,400,437),195,333,fill=red,width=3)
    d.text((324, 467), 'resolve edge',fill=red,font=ImageFont.truetype(font,15))
    d.line((34,690,478,690),fill=ink)
    d.text((34,708),'ITERATION / MATERIAL / ASSEMBLY',fill=ink,font=ImageFont.truetype(font,12))
    im.save(OUT / f'Study{variant}.png')
print(OUT)
