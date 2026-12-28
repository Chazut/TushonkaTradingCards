"""Build complete TTC downloads and smaller GitHub assets from the same two releases."""
import argparse
from contextlib import ExitStack
import hashlib
import json
from pathlib import Path
import xml.etree.ElementTree as ET
import zipfile

REPO = Path(__file__).resolve().parents[1]
PREFIX = 'SPT_Runtime/user/mods/Chazut-TTC/'
CATALOG = 'a91bb51b4101b8f058e9d727977a92a0bbceee3db5996ebc70a235f3fd42282f'
DLL = 'Tushonka.Server.dll'


def require(valid, msg):
    if not valid:
        raise ValueError(msg)


def check_metadata(dll, line, api, version):
    # Match complete short .NET user strings. A substring also matches assembly
    # attributes or the SPT version range when the mod version is computed at runtime.
    for marker in ('com.chazut.tushonkatradingcards', version, api, 'com.guro.dacard', '~3.0.0'):
        encoded = marker.encode('utf-16le')
        require(len(encoded) < 127 and bytes([len(encoded) + 1]) + encoded in dll,
                f'Missing metadata literal {marker} in the {line} build')
    require('ttc-probe.txt'.encode('utf-16le') not in dll, f'Test probe in {line} build')


def main(root, output):
    version = ET.parse(REPO / 'TTC.Server.csproj').findtext('.//Version')
    catalog = (root / 'catalog.json').read_bytes()
    require(hashlib.sha256(catalog).hexdigest() == CATALOG, 'Unexpected catalog')
    assets = ['catalog.json', 'Barlow-OFL.txt'] + [f'pack{i}.png' for i in range(5)]
    assets += sorted(f"cards/{img['set_id']}_{img['channel']}.png" for img in json.loads(catalog)['images'])
    require(len(assets) == len(set(assets)) == 15320, 'Unexpected asset inventory')
    targets = {}
    for line, api in [('4.1', '~4.1.5'), ('5.0', '~5.0.0')]:
        dll = (REPO / 'bin' / line / 'Release/net10.0' / DLL).read_bytes()
        check_metadata(dll, line, api, version)
        targets[line] = dll

    (output / 'GitHub').mkdir(parents=True, exist_ok=True)
    inventories = {}
    with ExitStack() as stack:
        def archive(folder, name):
            path = output / folder / f'TTC-{version}-{name}.zip'
            z = stack.enter_context(zipfile.ZipFile(path.with_suffix('.partial'), 'w', allowZip64=True))
            inventories[path] = (z, {})
            return z

        def write(z, name, data):
            method = zipfile.ZIP_STORED if name.endswith('.png') else zipfile.ZIP_DEFLATED
            z.writestr(PREFIX + name, data, compress_type=method)
            expected[z][PREFIX + name] = (len(data), hashlib.sha256(data).digest())

        full = {line: archive('', f'SPT-{line}') for line in targets}
        servers = {line: archive('GitHub', f'Server-SPT-{line}') for line in targets}
        parts = [archive('GitHub', f'Cards-{i}-of-2') for i in (1, 2)]
        expected = {z: inv for z, inv in inventories.values()}
        for z in [*full.values(), *servers.values()]:
            write(z, 'LICENSE.txt', (REPO / 'LICENSE').read_bytes())
        for line, dll in targets.items():
            for z in [full[line], servers[line]]:
                write(z, DLL, dll)
        # Keep each part independently extractable and balance their compressed sizes.
        for i, name in enumerate(assets):
            data = (root / name).read_bytes()
            if name.endswith('.png'):
                require(data.startswith(b'\x89PNG\r\n\x1a\n'), f'Bad PNG: {name}')
            for z in [*full.values(), min(parts, key=lambda a: a.fp.tell())]:
                write(z, name, data)
            if i % 3000 == 0:
                print(f'Packed {i}/{len(assets)} assets', flush=True)
        for line in targets:
            merged = expected[parts[0]] | expected[parts[1]] | expected[servers[line]]
            require(merged == expected[full[line]] and len(merged) == 15322, 'Inconsistent assets')

    for path, (_, inventory) in inventories.items():
        tmp = path.with_suffix('.partial')
        if path.parent.name == 'GitHub':
            require(tmp.stat().st_size < 2**31, f'Oversized GitHub asset: {path}')
        with zipfile.ZipFile(tmp) as z:
            require(z.namelist() == list(inventory), f'Bad inventory in {path}')
            for name, (size, digest) in inventory.items():
                data = z.read(name)
                require(len(data) == size and hashlib.sha256(data).digest() == digest, f'Bad file: {name}')
        print(f'Checked {path.name} ({len(inventory)} files)', flush=True)
    for path in inventories:
        path.with_suffix('.partial').replace(path)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('art', type=Path, help='Directory with catalog.json, cards, pack images and Barlow-OFL.txt')
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    main(args.art, args.output)
