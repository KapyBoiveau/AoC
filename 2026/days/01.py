from pathlib import Path
from collections import Counter
from math import prod

day = Path(__file__).stem[-2:]
lines = Path(f'./inputs/{day}.txt').read_text().split()
counts = Counter(map(int, lines))
ordered = sorted(counts, key=counts.get) # sorted by frequency

print(prod(ordered[-3:])) # part 1 / top 3
print(prod(ordered[:3])) # part 2 / bottom 3