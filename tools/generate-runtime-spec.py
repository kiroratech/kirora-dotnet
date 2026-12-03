#!/usr/bin/env python3
"""Writes the compact contract the SDK embeds for runtime validation.

The pinned spec/openapi.json carries prose, examples and navigation metadata the validator never reads.
This keeps every structural keyword and drops only documentation keywords, so the package is smaller and
the first request parses less JSON. Keys inside name maps (properties, paths, responses...) are never dropped,
so a field that happens to be called "description" or "tags" survives.
"""
import json
import sys
from pathlib import Path

root = Path(__file__).resolve().parents[1]
spec_dir = root / 'spec'
# ContractValidator reads no vendor extensions, so every x-* keyword is dropped along with these.
DOC_KEYWORDS = {'description', 'summary', 'example', 'examples', 'externalDocs', 'tags', 'title', 'deprecated'}
TOP_LEVEL_DROPS = {'info', 'servers', 'tags', 'webhooks'}
NAME_MAPS = {'properties', 'patternProperties', 'paths', 'responses', 'content', 'headers', 'schemas', 'parameters',
             'requestBodies', 'securitySchemes', 'links', 'callbacks', 'mapping', '$defs', 'definitions',
             'dependentSchemas', 'encoding'}
# Literal JSON values, not schemas: copied verbatim so their contents are never treated as keywords.
LITERALS = {'const', 'enum', 'default'}


def strip(value):
    if isinstance(value, list):
        return [strip(item) for item in value]
    if not isinstance(value, dict):
        return value
    result = {}
    for key, child in value.items():
        if key in DOC_KEYWORDS or key.startswith('x-'):
            continue
        if key in LITERALS:
            result[key] = child
        elif key in NAME_MAPS and isinstance(child, dict):
            # Keys of a name map are names (a property called "description" survives), not keywords.
            result[key] = {name: strip(item) for name, item in child.items()}
        else:
            result[key] = strip(child)
    return result


def compact(document):
    return json.dumps(document, separators=(',', ':'), ensure_ascii=False) + '\n'


spec = json.loads((spec_dir / 'openapi.json').read_text(encoding='utf-8'))
# ContractValidator indexes operations by operationId, so a duplicate would break every call at runtime.
ids = [op['operationId'] for item in spec['paths'].values() for op in item.values() if isinstance(op, dict) and 'operationId' in op]
if duplicates := sorted({i for i in ids if ids.count(i) > 1}):
    raise SystemExit('Duplicate operationIds in spec/openapi.json: ' + ', '.join(duplicates))
runtime = strip({key: value for key, value in spec.items() if key not in TOP_LEVEL_DROPS})
outputs = {
    spec_dir / 'runtime' / 'openapi.min.json': compact(runtime),
    spec_dir / 'runtime' / 'core-unions.min.json': compact(json.loads((spec_dir / 'core-unions.json').read_text(encoding='utf-8'))),
}
for path, content in outputs.items():
    if '--check' in sys.argv:
        if not path.exists() or path.read_text(encoding='utf-8') != content:
            raise SystemExit(f'{path.relative_to(root)} is stale; run python3 tools/generate-runtime-spec.py')
    else:
        path.parent.mkdir(exist_ok=True)
        path.write_text(content, encoding='utf-8')
size = sum(len(content.encode('utf-8')) for content in outputs.values())
print(f'Runtime contract {"verified" if "--check" in sys.argv else "written"}: {size:,} bytes embedded (pinned spec is {(spec_dir / "openapi.json").stat().st_size:,}).')
