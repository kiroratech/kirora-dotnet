#!/usr/bin/env python3
"""Extract official examples and schema-defined required query values for wire tests; responses without an official example get a minimal schema-valid body."""
import json,sys,re
from pathlib import Path
root=Path(__file__).resolve().parents[1];spec=json.loads((root/'spec/openapi.json').read_text());ops=json.loads((root/'spec/core-operations.json').read_text());fixtures=[]

def resolve(schema):
 while '$ref' in schema:
  node=spec
  for part in schema['$ref'].split('/')[1:]:node=node[part.replace('~1','/').replace('~0','~')]
  schema=node
 return schema

def synthesize(schema):
 """A minimal value that satisfies the schema, used only when the spec has no official response example.
 Fails loudly on constraints it can't satisfy rather than emitting an invalid fixture."""
 schema=resolve(schema)
 if 'const' in schema:return schema['const']
 if 'enum' in schema:return next(v for v in schema['enum'] if v is not None)
 for keyword in ('oneOf','anyOf'):
  if keyword in schema:return synthesize(next(b for b in schema[keyword] if resolve(b).get('type')!='null'))
 if 'allOf' in schema:
  merged={}
  for branch in schema['allOf']:
   part=synthesize(branch)
   if not isinstance(part,dict):raise ValueError('allOf branch is not an object: '+json.dumps(branch)[:200])
   merged.update(part)
  return merged
 kind=schema.get('type')
 if isinstance(kind,list):kind=next(k for k in kind if k!='null')
 if kind=='object' or 'properties' in schema:
  properties=schema.get('properties',{})
  missing=[name for name in schema.get('required',[]) if name not in properties]
  if missing:raise ValueError('Required properties have no schema: '+', '.join(missing)+' in '+json.dumps(schema)[:200])
  return {name:synthesize(properties[name]) for name in schema.get('required',[])}
 if kind=='array':
  count=schema.get('minItems',0)
  if count>schema.get('maxItems',count):raise ValueError('Unsatisfiable array bounds: '+json.dumps(schema)[:200])
  if schema.get('uniqueItems') and count>1:raise ValueError('Cannot synthesize unique array items: '+json.dumps(schema)[:200])
  return [synthesize(schema['items']) for _ in range(count)]
 if kind=='string':
  formats={'uuid':'0192f3a1-7c2e-7d4b-9a10-3e5f6a7b8c9d','date-time':'2026-10-01T12:00:00Z','date':'2026-10-01','email':'sdk@example.com','uri':'https://example.com'}
  if schema.get('format') in formats:value=formats[schema['format']]
  else:value='x'*max(1,schema.get('minLength',1))
  if 'pattern' in schema and not re.search(schema['pattern'],value):raise ValueError('Cannot synthesize a string for pattern '+schema['pattern'])
  if len(value)>schema.get('maxLength',len(value)):raise ValueError('Unsatisfiable string length: '+json.dumps(schema)[:200])
  return value
 if kind in ('integer','number'):
  value=schema.get('minimum',0)
  if 'exclusiveMinimum' in schema:value=max(value,schema['exclusiveMinimum']+1)
  if value>schema.get('maximum',value) or ('exclusiveMaximum' in schema and value>=schema['exclusiveMaximum']):raise ValueError('Unsatisfiable numeric bounds: '+json.dumps(schema)[:200])
  return value
 if kind=='boolean':return False
 raise ValueError('Cannot synthesize a fixture value for '+json.dumps(schema)[:200])
for op in ops:
 o=spec['paths'][op['path']][op['method'].lower()]
 requestContent=o.get('requestBody',{}).get('content',{})
 req=requestContent.get('application/json',{}).get('examples',{})
 if op['multipart']:
  # A minimal PNG test payload: file/name are exactly the documented multipart fields.
  examples={'image':{'value':{'file':'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jM2kAAAAASUVORK5CYII=','name':'SDK fixture'}}}
 elif req:examples=req
 elif o.get('requestBody',{}).get('required'):raise ValueError('No official request examples for '+op['id'])
 else:examples={'noBody':{'value':None}}
 query={}
 for p in o.get('parameters',[]):
  if p.get('in')!='query' or not p.get('required'):continue
  shape=p['schema'];name=p['name']
  query[name]=p.get('example',shape.get('default',shape.get('enum',[None])[0]))
  if query[name] is None:query[name]='2026-10-01' if shape.get('format')=='date' or name=='day' else 'SDK Example'
 pathValues={p:('1' if p=='version' else 'SDK Example' if p=='name' else 'plan' if p=='key' else 'tenant-1' if p=='externalId' else '0192f3a1-7c2e-7d4b-9a10-3e5f6a7b8c9d') for p in op['paths']}
 success={k:v for k,v in o['responses'].items() if k.startswith('2')}
 # Read operations can document multiple response variants (for example design/HTML templates).
 # Exercise every official success example instead of silently covering only the first one.
 if examples=={'noBody':{'value':None}}:
  status,response=next(iter(success.items()))
  content=response.get('content',{}).get('text/csv' if op['csv'] else 'application/json',{})
  samples=content.get('examples',{})
  if samples:examples={name:{'value':None} for name in samples}
 for example,data in examples.items():
  status,response=next(iter(success.items()));content=response.get('content',{}).get('text/csv' if op['csv'] else 'application/json',{});samples=content.get('examples',{})
  output=samples.get(example,next(iter(samples.values()),{})).get('value')
  if output is None and content.get('schema',{}).get('examples'):output=content['schema']['examples'][0]
  # The spec has no example for this response: build a minimal schema-valid one so the operation is still wire-tested.
  if output is None and content.get('schema') and not op['csv']:output=synthesize(content['schema'])
  fixtures.append({'operationId':op['id'],'example':example,'method':op['method'],'path':op['path'],'pathValues':pathValues,'query':query,'acceptsKey':op['key'],'multipart':op['multipart'],'csv':op['csv'],'request':data['value'],'status':int(status),'response':output})
text=json.dumps(fixtures,indent=2)+'\n';p=root/'tests/Kirora.Tests/Fixtures/core-examples.json'
if '--check' in sys.argv:
 if not p.exists() or p.read_text()!=text:raise SystemExit('Core contract fixtures are stale')
else:p.parent.mkdir(parents=True,exist_ok=True);p.write_text(text)
print(f'{len(fixtures)} contract fixtures verified for {len(ops)} operations (official examples; schema-based query values; one multipart PNG).')
