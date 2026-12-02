targetScope = 'subscription'

param location string = 'swedencentral'
param resourceGroupName string
param appName string
param speechName string
param appServicePlanResourceId string
param foundryResourceGroupName string
param foundryAccountName string
param foundryProjectName string
param foundryProjectEndpoint string
param foundryAgentName string

var tags = {
  application: 'speech-diarization-webapp'
  environment: 'demo'
}

resource applicationResourceGroup 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: resourceGroupName
  location: location
  tags: tags
}

module application './application.bicep' = {
  name: '${appName}-resources'
  scope: applicationResourceGroup
  params: {
    location: location
    appName: appName
    speechName: speechName
    appServicePlanResourceId: appServicePlanResourceId
    foundryProjectEndpoint: foundryProjectEndpoint
    foundryAgentName: foundryAgentName
    tags: tags
  }
}

module foundryAccess './foundry-access.bicep' = {
  name: '${appName}-foundry-access'
  scope: resourceGroup(foundryResourceGroupName)
  params: {
    accountName: foundryAccountName
    projectName: foundryProjectName
    principalId: application.outputs.principalId
  }
}

output appUrl string = application.outputs.appUrl
output appResourceId string = application.outputs.appResourceId
output principalId string = application.outputs.principalId
output speechResourceId string = application.outputs.speechResourceId
output speechEndpoint string = application.outputs.speechEndpoint
output foundryProjectResourceId string = foundryAccess.outputs.projectResourceId
