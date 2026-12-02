from pathlib import Path
from itertools import pairwise

day = Path(__file__).stem[-2:]
program = Path(f'./inputs/{day}.txt').read_text().strip()
wp = {'o':0, 'y':1, 'g':2, 'b':3, 'v':4, 'r':5} # certains diraient que ça triche
order = sorted(set(program), key=wp.get, reverse=True) # sort the set of letters

def distance(pairs): # sum of distance between every pair
    return sum((wp[b] - wp[a]) % 6 or 6 for a, b in pairs) # 6 instead of 0 if similar

print(distance(pairwise('r' + program))) # part 1
extra = 6 * (len(program) - len(order)) # distance of similar letters
print(distance(pairwise(['r'] + order)) + extra) # part 2 / distance of distinct letters + extra