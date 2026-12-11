import sys
from PIL import Image, ImageDraw

RED, GREEN, YELLOW, PURPLE = (0xBE, 0x5A, 0x4C, 255), (0x54, 0x81, 0x00, 255), (0x93, 0x96, 0x4A, 255), (0x9D, 0x5C, 0x9D, 255)
WHITE, BLACK = (0xC4, 0xC4, 0xB0, 255), (0x23, 0x0F, 0x47, 255)
BACKGROUND, CELL, LINE = (37, 40, 48, 255), (58, 63, 75, 255), (78, 84, 98, 255)
CHECK_MARK = [".....##", "....##.", "##.##..", ".###...", "..#...."]


def is_mark(row, column):
    return 0 <= row < len(CHECK_MARK) and 0 <= column < len(CHECK_MARK[row]) and CHECK_MARK[row][column] == "#"


def is_next_to_mark(row, column):
    return any(is_mark(row + row_offset, column + column_offset) for row_offset in (-1, 0, 1) for column_offset in (-1, 0, 1))


def check_sprite():
    image = Image.new("RGBA", (9, 7), (0, 0, 0, 0))
    for row in range(7):
        for column in range(9):
            if is_mark(row - 1, column - 1):
                image.putpixel((column, row), WHITE)
            elif is_next_to_mark(row - 1, column - 1):
                image.putpixel((column, row), BLACK)
    return image


def cell_background(width, height):
    image = Image.new("RGBA", (width, height), CELL)
    draw = ImageDraw.Draw(image)
    for x in range(0, width, 16):
        draw.line([(x, 0), (x, height - 1)], fill=LINE)
    for y in range(0, height, 16):
        draw.line([(0, y), (width - 1, y)], fill=LINE)
    return image


def marked(rat, red, green, yellow, check, pen):
    width, height = rat.size
    image = cell_background(width, height)
    image.alpha_composite(rat)
    draw = ImageDraw.Draw(image)
    if pen:
        draw.rectangle([2, 2, 6, 6], fill=PURPLE)
    for lit, color, right in ((red, RED, 14), (green, GREEN, 8), (yellow, YELLOW, 2)):
        if lit:
            draw.rectangle([width - right - 6, 1, width - right, 7], fill=BLACK)
            draw.rectangle([width - right - 5, 2, width - right - 1, 6], fill=color)
    if check:
        image.alpha_composite(check_sprite(), (width - 10, height - 8))
    return image


def zoom(image, factor):
    return image.resize((image.width * factor, image.height * factor), Image.NEAREST)


def load_rat(sprite_dir, name):
    return Image.open(f"{sprite_dir}/{name}.png").convert("RGBA")


def arrange(rows, canvas, gap):
    total_height = sum(max(tile.height for tile in row) for row in rows) + gap * (len(rows) - 1)
    y = (canvas.height - total_height) // 2
    for row in rows:
        row_width = sum(tile.width for tile in row) + gap * (len(row) - 1)
        row_height = max(tile.height for tile in row)
        x = (canvas.width - row_width) // 2
        for tile in row:
            canvas.alpha_composite(tile, (x, y + row_height - tile.height))
            x += tile.width + gap
        y += row_height + gap
    return canvas


def sheet(sprite_dir, factor):
    combos = [(1, 1, 1, 1, 1), (1, 0, 0, 1, 0), (0, 1, 0, 0, 1), (0, 0, 1, 1, 0), (1, 1, 1, 1, 1)]
    rows = []
    for sex in ("m", "f"):
        names = [f"rat_{size}_{sex}" for size in ("s", "m", "l", "xl")] + ["rat_xxl_f_d" if sex == "f" else "rat_xxl_m"]
        rows.append([zoom(marked(load_rat(sprite_dir, name), *combo), factor) for name, combo in zip(names, combos)])
    gap = 4 * factor
    width = max(sum(tile.width for tile in row) + gap * (len(row) + 1) for row in rows)
    height = sum(max(tile.height for tile in row) for row in rows) + gap * (len(rows) + 1)
    return arrange(rows, Image.new("RGBA", (width, height), BACKGROUND), gap)


def preview(sprite_dir):
    layout = [
        [("rat_s_m", (1, 0, 0, 0, 1)), ("rat_m_f", (0, 1, 0, 0, 0)), ("rat_l_m", (0, 1, 0, 1, 1))],
        [("rat_xl_f", (1, 1, 0, 1, 0)), ("rat_xxl_m_d", (0, 0, 1, 1, 0))],
    ]
    rows = [[zoom(marked(load_rat(sprite_dir, name), *combo), 5) for name, combo in row] for row in layout]
    return arrange(rows, Image.new("RGBA", (960, 540), BACKGROUND), 20)


if __name__ == "__main__":
    mode, sprite_dir, out_path = sys.argv[1], sys.argv[2], sys.argv[3]
    if mode == "preview":
        preview(sprite_dir).save(out_path, optimize=True)
    else:
        sheet(sprite_dir, int(sys.argv[4])).save(out_path, optimize=True)
