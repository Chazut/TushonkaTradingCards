"""Read the DaCard manifests from an isolated SPT test host with default TTC settings."""
import argparse
import json
from pathlib import Path
import ssl
import urllib.request
import zlib

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('mod', type=Path)
parser.add_argument('port', type=int, nargs='?', default=18789)
parser.add_argument('--single', action='store_true', help='Use individual card GETs on SPT 5')
args = parser.parse_args()
root = args.mod
base = f'https://127.0.0.1:{args.port}'
context = ssl._create_unverified_context()
def fetch(path, payload=None):
    data = None if payload is None else json.dumps(payload).encode('utf-8')
    headers = {'Content-Type':'application/json','requestcompressed':'0','responsecompressed':'0'}
    request = urllib.request.Request(base + path, data=data, headers=headers)
    with urllib.request.urlopen(request,context=context,timeout=20) as response:
        body = response.read()
        if body.startswith(b'\x89PNG'):
            return body
        # SPT 5 honors responsecompressed. Older servers can still return zlib.
        return json.loads(body if body.lstrip().startswith((b'{', b'[')) else zlib.decompress(body))

catalog = json.loads((root/'catalog.json').read_bytes())
index = fetch('/dacard/index')
ids = [r['id'] for r in catalog['cards']]
assert set(ids) <= index['versions'].keys()
assert len([p for p in index['packs'] if p['tpl'] in {q['id'] for q in catalog['packs']}]) == 5
images = set()
def note(entry):
    for url in entry.get('textures',{}).values():
        if isinstance(url,str) and url.startswith('/dacard/img/'): images.add(url)
for pack in index['packs']:
    if pack['tpl'] in {q['id'] for q in catalog['packs']}: note(pack)
all_cards={}
for i in range(0,len(ids),80):
    batch = ids[i:i+80]
    if args.single:
        entries = {tpl: fetch('/dacard/card/' + tpl) for tpl in batch}
        assert all(card and card['tpl'] == tpl for tpl, card in entries.items())
    else:
        entries = fetch('/dacard/cards', {'tpls':batch})
    assert set(batch)==set(entries)
    all_cards.update(entries)
for card in all_cards.values():
    assert card['collection']=='Tushonka Trading Cards'
    note(card)
    layers = card['front']+card['back']
    for layer in layers: note(layer)
    if card['type']=='2d':
        assert len(card['foilLayers'])==8
        front = {l['key']:l for l in card['front']}
        effects = [front['card:front_'+slot] for slot in ('28','24','25')]
        assert [l['chance'] for l in effects] == [10,6,4], card['tpl']
        assert len({l['group'] for l in effects}) == 1 and effects[0]['group'], card['tpl']
    else:
        assert len(card['foilLayers'])==6
        base_id = next(r['id'] for r in catalog['cards'] if r['type']=='2d' and r['id_key']+'.prestige3d'==next(s['id_key'] for s in catalog['cards'] if s['id']==card['tpl']))
        base_price=all_cards[base_id]['price']*10
        assert card['price']+sum(l['price'] for l in layers if l.get('key')=='card:front_15')==base_price
        assert sorted(l['price'] for l in layers if l.get('key') in ('card:front_07','card:front_08','card:front_09'))==[.25*base_price,.5*base_price,base_price]
assert len(images)==len(catalog['images']), (len(images),len(catalog['images']))
for url in sorted(images)[::1200]:
    assert fetch(url)==(root/'cards'/url.split('/')[-1]).read_bytes()
print(len(all_cards),'cards,',len(images),'references, 3D premiums, samples and packs verified.')
