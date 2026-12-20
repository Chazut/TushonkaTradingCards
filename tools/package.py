"""Package only runtime assets. Keep settings, diagnostics and the test probe out of releases."""
from pathlib import Path
import hashlib
import json
import sys
import zipfile

root, output = map(Path, sys.argv[1:3])
license_path = Path(__file__).resolve().parents[1] / 'LICENSE'
prefix = 'SPT_Runtime/user/mods/Chazut-TTC/'
manifest = (root/'catalog.json').read_bytes()
assert hashlib.sha256(manifest).hexdigest() == 'a91bb51b4101b8f058e9d727977a92a0bbceee3db5996ebc70a235f3fd42282f'
names = ['Tushonka.Server.dll','LICENSE.txt','Barlow-OFL.txt','catalog.json'] + [f'pack{i}.png' for i in range(5)]
names += sorted('cards/'+i['set_id']+'_'+i['channel']+'.png' for i in json.loads(manifest)['images'])
assert len(names) == len(set(names)) == 15322
dll = (root / names[0]).read_bytes()
assert 'ttc-probe.txt'.encode('utf-16le') not in dll
tmp = output.with_suffix('.partial')
output.parent.mkdir(parents=True,exist_ok=True)
with zipfile.ZipFile(tmp, 'w', compression=zipfile.ZIP_DEFLATED, compresslevel=5, allowZip64=True) as z:
    for i, n in enumerate(names):
        z.write(license_path if n == 'LICENSE.txt' else root/n, prefix+n)
        if i % 3000 == 0: print('Packed',i,'of',len(names),flush=True)
with zipfile.ZipFile(tmp) as z:
    assert z.namelist()==[prefix+n for n in names]
    assert z.testzip() is None
    assert z.read(prefix+names[0])==dll
    assert z.read(prefix+'LICENSE.txt') == license_path.read_bytes()
print('SHA256',hashlib.file_digest(tmp.open('rb'),'sha256').hexdigest(),tmp.stat().st_size)
tmp.replace(output)
