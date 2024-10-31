# Configuration
The tool requires a `.env` file next to the executable.

The content should be as following:

```
apiToken=[PAT from Azure DevOps with read permissions on analytics, build and test management]
pipelineId=32
fromDate=20240926
toDate=[optional date in same format as fromDate]
branch=2024-3/master
```

Pipeline id can be found in Azure DevOps, it is in the url when you click on the pipeline name.  
E.g. `CrossDomainTest` has url `https://dev.azure.com/STARPLATFORM/STAR/_build?definitionId=32`, so the pipeline id is `32`.  
`CrossDomainTest-2024-4` has url `https://dev.azure.com/STARPLATFORM/STAR/_build?definitionId=157` and has pipeline id 157 and branch `2024-4/master`.

# Output

Output is printed to the console and the file analysis.json, which is placed next to the executable and is overwritten each run.