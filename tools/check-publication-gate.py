#!/usr/bin/env python3
"""Preflight runs without publication secrets and fails closed unless the nuget environment requires a reviewer.

Self-approval is allowed, so a single maintainer can publish; the approval is still a deliberate, recorded step.
"""
import json,os,urllib.request
repository=os.environ.get('GITHUB_REPOSITORY','');token=os.environ.get('GH_TOKEN','')
if not repository or not token:raise SystemExit('GitHub repository/read token is required for environment protection inspection')
url='https://api.github.com/repos/'+repository+'/environments/nuget'
request=urllib.request.Request(url,headers={'Authorization':'Bearer '+token,'Accept':'application/vnd.github+json','X-GitHub-Api-Version':'2022-11-28'})
try:
 with urllib.request.urlopen(request,timeout=30) as response:environment=json.load(response)
except Exception:raise SystemExit('Cannot verify nuget environment protection; publication is blocked')
reviewers=[rule for rule in environment.get('protection_rules',[]) if rule.get('type')=='required_reviewers' and rule.get('reviewers')]
if not reviewers:raise SystemExit('Configure required reviewers on the nuget environment before publication')
print('nuget has required reviewers. The environment job must still receive approval.')
