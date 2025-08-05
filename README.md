This project is supposed to provide a reference for how to get a access token via Entra ID.

# Motivation

Need arose from this while working on creating an MCP server for Azure DevOps, different from the one provided by Microsoft (See [GitHub: microsoft/azure-devops-mcp](https://github.com/microsoft/azure-devops-mcp)). I wanted something that would just Query things workitems and test plans... no editing.

For accessing AzureDevOps API, Microsoft no longer recommends using Personal Access Tokens and provided Entra ID as the alternative. See [Microsoft Dev Blogs: Reducing personal access token (PAT) usage across Azure DevOps](https://devblogs.microsoft.com/devops/reducing-pat-usage-across-azure-devops/). So here we are. This makes it easier to share with other devs anyways. No need to instruct them on how to configure their PAT - just sign in.

For this example program, I've chosen to use the scope `User.Read.All`, as that's something that exists in an Entra instance. To get an access token for AzureDevOps, you'll want to find the AzureDevOps application id in your Entra instance. See [Stack Overflow: Use of Secrets Managment tool](https://stackoverflow.com/questions/78088890/where-to-find-the-resource-uuid-of-azure-devops-organization).

Once located, the scope you'll want to use is `<AzureDevOps application id>/.default`.

# Quick Start

1. Clone this repository.
2. Register your app in Entra ID (see [Entra Setup](#entra-setup)).
3. Set your secrets using the .NET user-secrets tool (See [Use of Secrets Managment tool](use-of-secrets-managment-tool)):

4. Run the app:
```
dotnet run
```


# Entra Setup

In your instance of Entra ID (Azure Active Directory), you'll need to create a new **App Registration**:

1. **Go to** [Azure Portal](https://portal.azure.com/) → **Azure Active Directory** → **App registrations**.
2. **Click "New registration"** and fill in:
   - **Name:** Choose a name for your app.
   - **Supported account types:** Choose as appropriate for your scenario.
   - **Redirect URI:**  
     For this example `http://localhost` was used (add this in the "Redirect URI" section).
3. **After registration**, copy the **Application (client) ID** and **Directory (tenant) ID**.  
   You will use these as `AzureClientId` and `AzureTenantId`.


The token aquirer is requesting an access token as the app you're registering on your behalf with the requested scopes. 

The first time you sign in, you'll go to the normal user-select screen. Then you'll get a "Permissions Requested" page that lets you know you are granting the registered application the scopes. After the first time you go through the "Permissions Requested" page it may not show again unless you revoke those permissions.


# Use of Secrets Managment tool

In an effort to protect sensitive data, I've opted to use app-secrets to store the client and tenant id. See [Microsoft Learn: Safe storage of app secrets in development in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-9.0&tabs=windows).

If you're trying to run this console app locally, you'll need to run these commands with the client and tenant ids set up in Entra.

```
dotnet user-secrets set "AzureClientId" "<your client id>"
dotnet user-secrets set "AzureTenantId" "<your tenant id>"
```

# Using the Access Token

TODO Validate the snippit below works
```csharp
using var httpClient = new HttpClient();
var authHeader = accessToken.CreateAuthorizationHeader();
httpClient.DefaultRequestHeaders.Authorization =
    AuthenticationHeaderValue.Parse(authHeader);
```