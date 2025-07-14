import { InteractionType, PublicClientApplication } from '@azure/msal-browser';
import { MsalGuardConfiguration } from '@azure/msal-angular'
import { environment } from '../../environments/environment';
import { ApplicationConfig } from '@angular/core';

export const msaiInstance = new PublicClientApplication({
    auth: {
        clientId: environment.Azure.clientId,
        authority: `https://login.microsoftonline.com/${environment.Azure.tenantId}`,
        redirectUri: '/'
    },
    cache: {
        cacheLocation: 'localStorage',
    }
})

export const msaiGlueconfig : MsalGuardConfiguration = {
    interactionType: InteractionType.Redirect,
    authRequest: {
        scopes: ['user.read']
    }
}

export const msalConfig : ApplicationConfig ={
    providers: [
        {
            provide: 'MSAL_INSTANCE',
            useValue: msaiInstance
        },
        {
            provide: 'MSAL_GUARD_CONFIG',
            useValue: msaiGlueconfig
        }
    ]
}