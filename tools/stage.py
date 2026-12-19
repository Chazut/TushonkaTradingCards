"""Stage the approved collection from the lossless TTC export. Requires Python 3."""
import hashlib
import json
from pathlib import Path
import re
import shutil
import sys
import zipfile

src, dest = map(Path, sys.argv[1:3])
assets = dest / "cards"
assets.mkdir(parents=True, exist_ok=True)
with zipfile.ZipFile(src) as z:
    raw = z.read('dacard-collection.json')
    m = json.loads(raw)
    assert m['collection']['id'] == '7cc4c2b91ad4be8f24e491c3'
    assert len(m['cards']) == 600 and len(m['packs']) == 5 and len(m['layers']) == 9603
    assert len(m['images']) == 15313 and not m['stickers'] and not m['packCards']
    names = {i['set_id']+'_'+i['channel']+'.png' for i in m['images']}
    assert len(names) == len(m['images'])
    for name in sorted(names):
        assert re.fullmatch('[a-z0-9]+_[a-z0-9]+[.]png', name)
        with z.open('collection/' + name) as inp, (assets / name).open('wb') as out:
            shutil.copyfileobj(inp, out, length=262144)
    for i, pack in enumerate(m['packs']):
        (dest / ('pack'+str(i)+'.png')).write_bytes(z.read('collection/thumbs/'+pack['id']+'.png'))
    (dest / 'catalog.json').write_bytes(raw)
    print(len(names), 'textures. Catalog SHA-256', hashlib.sha256(raw).hexdigest())
