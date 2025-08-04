using Microsoft.Identity.Client;
using System;
using System.Threading.Tasks;

public class AdalTokenAcquirer
{
    private const string ClientId = "YOUR_CLIENT_ID"; // Register your app in Azure AD
    private const string TenantId = "YOUR_TENANT_ID"; // Or "common" for multi-tenant apps
    private const string AadAuthority = $"https://login.microsoftonline.com/{TenantId}";
    private const string AzureDevOpsResourceId = "499b84ac-1321-427f-aa17-267ca6975798"; // Azure DevOps resource ID

    public async Task<string> GetAzureDevOpsAccessTokenAsync()
    {
        var app = PublicClientApplicationBuilder.Create(ClientId)
            .WithAuthority(AadAuthority)
            .WithRedirectUri("http://localhost") // Or your registered redirect URI
            .Build();

        string[] scopes = { $"{AzureDevOpsResourceId}/.default" };

        AuthenticationResult result;

        // TODO take a look at token cache first...
        // TODO Look at windows user for account?
        // var accounts = await app.GetAccountsAsync(); ??
        // for now, acquire interactively
        result = await app.AcquireTokenInteractive(scopes)
                              .ExecuteAsync();


        return result.AccessToken;
    }
}