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
    --values ./base-values/global.yaml \
    --values "./base-values/environments/$Environment/values.yaml" \
    --wait \
    --wait-for-jobs \
    --timeout 20m \
    --debug

echo "Main deployment completed successfully" 