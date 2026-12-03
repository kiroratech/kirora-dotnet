"""Small deterministic XML documentation helper for public declarations without their own docs."""
import re


def words(name):
    """Turns a PascalCase type name into lower-case words: ListContactsQuery -> list contacts query."""
    text = re.sub(r'(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])', ' ', name).lower()
    return ' '.join(ACRONYMS.get(word, word) for word in text.split())


ACRONYMS = {'api': 'API', 'id': 'ID', 'ids': 'IDs', 'url': 'URL', 'csv': 'CSV', 'html': 'HTML', 'sms': 'SMS', 'rfm': 'RFM', 'dns': 'DNS'}


def type_summary(name):
    for suffix, template in (
        ('Resource', 'Operations on {}. Access it from a <see cref="Kirora.KiroraClient"/> property.'),
        ('Query', 'Query parameters for the {} request.'),
        ('Input', 'The {} request body.'),
        ('Response', 'The {} response.'),
        ('Result', 'The {} result.'),
    ):
        if name.endswith(suffix) and name != suffix:
            return template.format(words(name[:-len(suffix)]))
    return 'The {} object.'.format(words(name))


def member_summary(line):
    implicit = re.search(r'implicit operator (\w+)\(([\w.<>]+) value\)', line)
    if implicit:
        return 'Wraps a <see cref="{}"/> value as this union.'.format(implicit.group(2)) if '<' not in implicit.group(2) \
            else 'Wraps a value as this union.'
    if re.search(r'\bpublic object Value\b', line):
        return 'The variant this union holds. Use <see cref="As{T}"/> or pattern matching to read it.'
    if re.search(r'\bT As<T>\(', line):
        return 'Returns the variant as <typeparamref name="T"/>. Throws <see cref="System.InvalidOperationException"/> if the union holds another variant.'
    if re.search(r'\bAdditionalProperties\b', line):
        return 'Fields the API returned that this version of the SDK does not model.'
    if re.search(r'\bpublic override\b', line):
        return None
    prop = re.search(r'(\w+)\s*\{\s*get;', line)
    if prop:
        return 'The {}.'.format(words(prop.group(1)))
    return 'Performs the documented operation.'


def document(text):
    result = []
    for line in text.splitlines():
        if re.match(r'\s*public ', line):
            index = len(result)
            while index and result[index - 1].lstrip().startswith('['):
                index -= 1
            if not index or not result[index - 1].lstrip().startswith('///'):
                indent = ' ' * (len(line) - len(line.lstrip()))
                name = re.search(r'(?:class|struct|record)\s+(\w+)', line)
                description = type_summary(name.group(1)) if name else member_summary(line)
                result.insert(index, indent + ('/// <inheritdoc/>' if description is None else '/// <summary>' + description + '</summary>'))
        result.append(line)
    return '\n'.join(result) + '\n'
