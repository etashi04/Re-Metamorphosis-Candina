"""Package the verified local installer and payload; no game installation access."""
from pathlib import Path
import hashlib,json,zipfile,argparse

root=Path(__file__).resolve().parent
parser=argparse.ArgumentParser()
parser.add_argument('--installer',type=Path,required=True)
parser.add_argument('--output',type=Path,required=True)
args=parser.parse_args()
manifest=json.loads((root/'manifest.json').read_text(encoding='utf-8'))
version=manifest['version'];name='ReMetamorphosisCandina_Korean_Patch'
expected={f['path']:f['after'] for f in manifest['files']}
def digest(data):return hashlib.sha256(data).hexdigest()
with zipfile.ZipFile(root/'payload.zip') as payload:
 assert payload.testzip() is None
 contents={n:payload.read(n) for n in payload.namelist()}
assert {n:digest(data) for n,data in contents.items()}==expected
assert expected==dict(line.split('\t') for line in (root/'patched-files.tsv').read_text(encoding='utf-8').splitlines())
args.output.mkdir(parents=True,exist_ok=True)
auto=args.output/f'{name}_v{version}.zip'
manual=args.output/f'{name}_Manual_v{version}.zip'
for target in [auto,manual,args.output/'SHA256SUMS.txt']:
 if target.exists():raise FileExistsError(f'Use an empty output directory: {target.name}')
for target,readme in [(auto,'README_자동.txt'),(manual,'README_수동.txt')]:
 with zipfile.ZipFile(target,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=9) as archive:
  if target==auto:archive.write(args.installer,f'Re메타모르포제 캔디나 한국어 패치 v{version}.exe')
  else:
   for path,data in contents.items():archive.writestr('패치파일/'+path,data)
  archive.write(root/readme,'README.txt')
  archive.write(root/'제3자_라이선스_고지.txt','제3자_라이선스_고지.txt')
 with zipfile.ZipFile(target) as archive:assert archive.testzip() is None
(args.output/'SHA256SUMS.txt').write_text(''.join(digest(p.read_bytes())+'  '+p.name+'\n' for p in [auto,manual]),encoding='utf-8')
print('Created Auto, Manual and SHA256SUMS.txt. Validate the installer before publishing.')
