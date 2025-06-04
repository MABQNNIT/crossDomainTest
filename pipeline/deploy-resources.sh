#!/bin/bash

# Exit on error
set -e

# Check if required environment variables are set
if [ -z "$Namespace" ] || [ -z "$Environment" ]; then
    echo "Error: Namespace and Environment variables must be set"
    exit 1
fi

# Apply kustomize resources
echo "Applying kustomize resources..."
kubectl apply -k ./resources/configmaps/ -n $Namespace
kubectl apply -k ./resources/volumes/ -n $Namespace

sleep 20

# Install/Upgrade star-config
echo "Installing/Upgrading star-config..."
helm upgrade --install star-config \
    oci://starplatform.azurecr.io/helm/star-config \
    --namespace "$Namespace" \
    --version ">=2025.2.0 <2025.3.0-0" \
    --values ./base-values/global.yaml \
    --values "./base-values/environments/$Environment/values.yaml" \
    --wait \
    --wait-for-jobs \
    --timeout 5m

sleep 20

# Install/Upgrade ca-bundler
echo "Installing/Upgrading ca-bundler..."
helm upgrade --install ca-bundler \
    oci://starplatform.azurecr.io/helm/ca-bundler \
    --namespace "$Namespace" \
    --version ">=2025.2.0 <2025.3.0-0" \
    --values ./base-values/global.yaml \
    --values "./base-values/environments/$Environment/values.yaml" \
    --wait \
    --wait-for-jobs \
    --timeout 1m

# Debug ca-bundler rollout
kubectl get events -n "$Namespace"

echo "Resource deployment completed successfully" 