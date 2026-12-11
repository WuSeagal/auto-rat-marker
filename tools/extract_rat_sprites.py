import sys
import UnityPy

game_data_dir, out_dir = sys.argv[1], sys.argv[2]
environment = UnityPy.load(game_data_dir + "/resources.assets")
for asset in environment.objects:
    if asset.type.name != "Sprite":
        continue
    sprite = asset.read()
    name = sprite.m_Name
    parts = name.split("_")
    if parts[0] == "rat" and len(parts) in (3, 4) and parts[1] in ("s", "m", "l", "xl", "xxl") and parts[2] in ("m", "f"):
        sprite.image.save(f"{out_dir}/{name}.png")
        print(name)
