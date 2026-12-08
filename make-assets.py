"""Generate placeholder tile/splash assets for the PepperOS UWP shell.

Solid dark-green background, white letter, green accent bar. No AI images.
"""
import os
from PIL import Image, ImageDraw, ImageFont

OUT = os.path.expanduser("~/workspace/pepper-os-uwp/PepperOS/Assets")
os.makedirs(OUT, exist_ok=True)

BG = (13, 27, 18, 255)
FG = (255, 255, 255, 255)
ACCENT = (90, 200, 120, 255)


def font_for(size):
    for path in ("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
                 "/usr/share/fonts/TTF/DejaVuSans-Bold.ttf"):
        if os.path.exists(path):
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()


def make(name, w, h, text, fontsize):
    img = Image.new("RGBA", (w, h), BG)
    d = ImageDraw.Draw(img)
    d.rectangle([0, h - 8, w, h], fill=ACCENT)
    f = font_for(fontsize)
    bbox = d.textbbox((0, 0), text, font=f)
    tw, th = bbox[2] - bbox[0], bbox[3] - bbox[1]
    d.text(((w - tw) // 2, (h - th) // 2 - 4), text, font=f, fill=FG)
    img.save(os.path.join(OUT, name), "PNG")
    print("wrote", name, img.size)


make("StoreLogo.png", 50, 50, "P", 32)
make("Square150x150Logo.png", 150, 150, "P", 96)
make("Square44x44Logo.png", 44, 44, "P", 28)
make("Wide310x150Logo.png", 310, 150, "PepperOS", 44)
make("SplashScreen.png", 620, 300, "PepperOS", 72)
make("LockScreenLogo.png", 24, 24, "P", 16)
