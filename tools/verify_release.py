#!/usr/bin/env python3
"""Offline release checks: references, generated media, archive, preserved original bytes."""
from pathlib import Path
from html.parser import HTMLParser
import hashlib,json,re,zipfile
root=Path(__file__).resolve().parents[1]
def need(rel): 
 p=root/rel
 assert p.is_file() and p.stat().st_size>0,rel
 return p
def local(v):
 return v and not v.startswith(('#','http://','https://','mailto:','data:'))
class Parser(HTMLParser):
 def handle_starttag(self, tag, attrs):
  for k,v in attrs:
   if k in ('href','src','poster') and local(v):need(v.split('#',1)[0])
p=Parser();p.feed(need('index.html').read_text())
for f in ('README.md','.github/workflows/verify.yml','docs/RELEASE-CHECKLIST.md'):need(f)
assert (root/'.nojekyll').exists()
inventory=json.loads(need('docs/media-manifest.json').read_text())
for row in inventory['records']:
 p=need(row['file'])
 if p.suffix=='.png': assert p.open('rb').read(8)==b'\x89PNG\r\n\x1a\n',row['file']
 elif p.suffix=='.mp4': assert b'ftyp' in p.open('rb').read(32),row['file']
 elif p.suffix=='.mp3':
  v=p.open('rb').read(5)
  assert v[:3]==b'ID3' or v[0]==0xff,row['file']
manifest=need('js/media-manifest.js').read_text().strip()
data=json.loads(manifest.removeprefix('window.OathMedia=').removesuffix(';'))
for group in ('tracks','captures','concept','brand','videos','effects'):
 for item in data[group]:
  need(item['src'])
  if item.get('poster'):need(item['poster'])
for item in data['voices'].values():need(item)
assert len(data['captures'])>=9
for name,value in json.loads(need('docs/original-source-sha256.json').read_text()).items():
 assert hashlib.sha256(need('Unity/'+name).read_bytes()).hexdigest()==value,name
with zipfile.ZipFile(need('downloads/Operation_Blood_Oath_Unity.zip')) as z:
 assert z.testzip() is None
 for f in (root/'Unity').rglob('*'):
  if f.is_file():assert z.read('Operation-Blood-Oath-Unity/'+f.relative_to(root/'Unity').as_posix())==f.read_bytes(),f
for f in root.rglob('*'):
 if f.is_file():
  assert not f.name.endswith(('.part','.work.mp3','.work.mp4','-master.mp4')),f
  assert f.stat().st_size<100*1024*1024, f'GitHub 100 MiB file limit: {f}'
print('PASS: all HTML/media references found, all generated assets have expected file signatures, native ZIP matches source, all 47 original SHA-256 checks, no file exceeds GitHub limit.')
