"""Package the RDPDesk PNG master into Windows icon sizes (requires Pillow)."""

from pathlib import Path
from shutil import copy2

from PIL import Image


ROOT = Path(__file__).resolve().parent.parent
SIZES = (16, 24, 32, 48, 64, 96, 128, 256, 512)


def main():
    with Image.open(ROOT / "Images/RDPDesk.png") as master:
        image = master.convert("RGBA")
        for size in SIZES:
            image.resize((size, size), Image.Resampling.LANCZOS).save(
                ROOT / f"Images/RDPDesk_{size}x{size}.png"
            )
        icon = ROOT / "Images/RDPDesk.ico"
        image.save(icon, format="ICO", sizes=[(n, n) for n in (16, 24, 32, 48, 64, 128, 256)])
        copy2(icon, ROOT / "Source/RDPDesk/RDPDesk.ico")
        preview = ROOT / "Source/RDPDesk/Resources/Brand/RDPDesk.png"
        preview.parent.mkdir(parents=True, exist_ok=True)
        copy2(ROOT / "Images/RDPDesk_256x256.png", preview)


if __name__ == "__main__":
    main()
