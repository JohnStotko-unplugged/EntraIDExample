using Microsoft.Identity.Client;
using System;
using System.Threading.Tasks;

public class AdalTokenAcquirer
{
    public string ClientId { get; init; } = String.Empty;
    public string TenantId { get; init; } = String.Empty;
    public List<string> Scopes { get; set; } = [];


    public async Task<AuthenticationResult> GetAzureDevOpsAccessTokenAsync()
    {
        string aadAuthority = $"https://login.microsoftonline.com/{TenantId}";

        var app = PublicClientApplicationBuilder.Create(ClientId)
            .WithAuthority(aadAuthority)
            .WithRedirectUri("http://localhost") // Or your registered redirect URI
            .Build();

        string[] scopes = Scopes.ToArray();

        AuthenticationResult result;

        // TODO take a look at token cache first...
        // TODO Look at windows user for account?
        // var accounts = await app.GetAccountsAsync(); ??
        // for now, acquire interactively
        result = await app.AcquireTokenInteractive(scopes)
                              .ExecuteAsync();


        return result;
    }
}