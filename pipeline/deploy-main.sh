#!/bin/bash

# Exit on error
set -e

# Check if required environment variables are set
if [ -z "$Namespace" ] || [ -z "$Environment" ] || [ -z "$TestResultsHostPath" ] || [ -z "$Starplatform_Nuget_Apikey" ]; then
    echo "Error: Required environment variables must be set (Namespace, Environment, TestResultsHostPath, Starplatform_Nuget_Apikey)"
    exit 1
fi

# Install/Upgrade cross-domain-test chart
echo "Installing/Upgrading cross-domain-test..."

helm upgrade --install cross-domain-test \
    oci://starplatform.azurecr.io/helm/cross-domain-test \
    --namespace "$Namespace" \
    --version "$Version" \
    --set volume.testResults.hostPath="$TestResultsHostPath" \
    --values ../pipeline/base-values/global.yaml \
    --values "../pipeline/base-values/$Environment/values.yaml" \
    --wait \
    --wait-for-jobs \
    --timeout 2m

mkdir -p $(Build.ArtifactStagingDirectory)/test-results

POD_NAME=$(kubectl get pods -n $Namespace -o jsonpath='{.items[*].metadata.name}' | tr ' ' '\n' | grep "^cross-domain-test-" | head -n 1)

kubectl cp -n $Namespace $POD_NAME:/app/test-results $(Build.ArtifactStagingDirectory)/test-results

echo "Main deployment completed successfully" 