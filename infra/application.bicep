param location string
param appName string
param speechName string
param appServicePlanResourceId string
param foundryProjectEndpoint string
param foundryAgentName string
param tags object

resource speech 'Microsoft.CognitiveServices/accounts@2025-06-01' = {
  name: speechName
  location: location
  kind: 'SpeechServices'
  sku: {
    name: 'S0'
  }
  tags: tags
  properties: {
    customSubDomainName: speechName
    disableLocalAuth: true
    publicNetworkAccess: 'Enabled'
  }
}

resource webApp 'Microsoft.Web/sites@2024-11-01' = {
  name: appName
  location: location
  kind: 'app,linux'
  tags: tags
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: appServicePlanResourceId
    httpsOnly: true
    publicNetworkAccess: 'Enabled'
    clientAffinityEnabled: true
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      alwaysOn: true
      webSocketsEnabled: true
      http20Enabled: true
      minTlsVersion: '1.2'
      scmMinTlsVersion: '1.2'
      ftpsState: 'Disabled'
      healthCheckPath: '/health'
      appSettings: [
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: 'Production'
        }
        {
          name: 'AzureSpeech__Endpoint'
          value: 'https://${speechName}.cognitiveservices.azure.com/'
        }
        {
          name: 'AzureSpeech__ResourceId'
          value: speech.id
        }
        {
          name: 'AzureAI__ProjectEndpoint'
          value: foundryProjectEndpoint
        }
        {
          name: 'AzureAI__AgentName'
          value: foundryAgentName
        }
        {
          name: 'Recognition__Language'
          value: 'ja-JP'
        }
        {
          name: 'BasicAuth__Username'
          value: ''
        }
        {
          name: 'BasicAuth__Password'
          value: ''
        }
        {
          name: 'SCM_DO_BUILD_DURING_DEPLOYMENT'
          value: 'false'
        }
        {
          name: 'WEBSITE_RUN_FROM_PACKAGE'
          value: '1'
        }
      ]
    }
  }
}

resource speechAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(speech.id, webApp.id, 'speech-user')
  scope: speech
  properties: {
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', 'f2dc8367-1007-4938-bd23-fe263f013447')
    principalId: webApp.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

resource logs 'Microsoft.Web/sites/config@2024-11-01' = {
  parent: webApp
  name: 'logs'
  properties: {
    applicationLogs: {
      fileSystem: {
        level: 'Information'
      }
    }
    httpLogs: {
      fileSystem: {
        enabled: true
        retentionInDays: 7
        retentionInMb: 25
      }
    }
  }
}

resource scmBasicAuth 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-11-01' = {
  parent: webApp
  name: 'scm'
  properties: {
    allow: false
  }
}

resource ftpBasicAuth 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-11-01' = {
  parent: webApp
  name: 'ftp'
  properties: {
    allow: false
  }
}

output appUrl string = 'https://${webApp.properties.defaultHostName}'
output appResourceId string = webApp.id
output principalId string = webApp.identity.principalId
output speechResourceId string = speech.id
output speechEndpoint string = 'https://${speechName}.cognitiveservices.azure.com/'
