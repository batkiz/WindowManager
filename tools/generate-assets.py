from pathlib import Path
import sys

from PIL import Image


source = Path(sys.argv[1])
output = Path(sys.argv[2])
output.mkdir(parents=True, exist_ok=True)

image = Image.open(source).convert("RGBA")


def square(name: str, size: int) -> None:
    image.resize((size, size), Image.Resampling.LANCZOS).save(output / name)


def canvas(name: str, width: int, height: int, icon_size: int) -> None:
    result = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    icon = image.resize((icon_size, icon_size), Image.Resampling.LANCZOS)
    result.alpha_composite(icon, ((width - icon_size) // 2, (height - icon_size) // 2))
    result.save(output / name)


square("StoreLogo.png", 50)
square("LockScreenLogo.scale-200.png", 48)
square("Square150x150Logo.scale-200.png", 300)
square("Square44x44Logo.scale-200.png", 88)
square("Square44x44Logo.targetsize-24_altform-unplated.png", 24)
canvas("Wide310x150Logo.scale-200.png", 620, 300, 280)
canvas("SplashScreen.scale-200.png", 1240, 600, 480)
