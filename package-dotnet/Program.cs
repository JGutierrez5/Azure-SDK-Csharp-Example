// Required namespaces for Azure SDK and async tasks
using Azure.Identity;                           // For DefaultAzureCredential (auth with Azure CLI, env vars, etc.)
using Azure.ResourceManager;                    // Core Azure Resource Manager (ARM) client
using Azure.ResourceManager.Resources;          // Manage resource groups
using Azure.ResourceManager.Storage;            // Manage storage accounts
using Azure.ResourceManager.Storage.Models;     // Storage account models (SKU, Kind, AccessTier)
using System.Threading.Tasks;                   // Async/await support
using Azure;                                    // Contains WaitUntil enum

class Program
{
    // Main entry point of the program (async because we await Azure operations)
    static async Task Main(string[] args)
    {
        // -------------------- VARIABLES --------------------
        string subscriptionId = "95c52da9-50cf-4525-9f80-cee0ecbfe2be"; // Your Azure subscription ID
        string resourceGroupName = "my-sdk-rg";                         // Name of the resource group to create or reuse
        string storageAccountName = "jg245lab01";                       // Storage account name (must be lowercase & globally unique)
        string location = "chilecentral";                               // Azure region for deployment

        // -------------------- AUTHENTICATION --------------------
        // Authenticate to Azure using DefaultAzureCredential (works with az login, VS Code, managed identity, etc.)
        var armClient = new ArmClient(new DefaultAzureCredential());

        // -------------------- SUBSCRIPTION --------------------
        // Get a reference to the specific subscription resource using its ID
        var subscription = armClient.GetSubscriptionResource(
            SubscriptionResource.CreateResourceIdentifier(subscriptionId));

        // -------------------- RESOURCE GROUP --------------------
        // Create or update the resource group in the chosen location
        var rgLro = await subscription.GetResourceGroups().CreateOrUpdateAsync(
            WaitUntil.Completed,                // Wait until the operation completes
            resourceGroupName,                  // Resource group name
            new ResourceGroupData(location));   // Data object with region info
        var resourceGroup = rgLro.Value;        // Get the created/updated resource group object

        // -------------------- STORAGE ACCOUNT CONFIG --------------------
        // Define storage account parameters:
        // - SKU: Standard_LRS (Locally Redundant Storage)
        // - Kind: StorageV2 (general purpose, supports blobs, queues, tables, files)
        // - Location: same as the resource group
        var createParams = new StorageAccountCreateOrUpdateContent(
            new StorageSku(StorageSkuName.StandardLrs), // SKU type
            StorageKind.StorageV2,                      // Kind of storage account
            location)                                   // Deployment region
        {
            AccessTier = StorageAccountAccessTier.Hot   // Access tier (Hot: optimized for frequent access)
        };

        // -------------------- STORAGE ACCOUNT CREATION --------------------
        // Create or update the storage account with the defined parameters
        var saLro = await resourceGroup.GetStorageAccounts().CreateOrUpdateAsync(
            WaitUntil.Completed,        // Wait until the operation finishes
            storageAccountName,         // Storage account name
            createParams);              // Parameters defined above
        var storageAccount = saLro.Value; // Get the created storage account object

        // -------------------- OUTPUT --------------------
        // Print confirmation message with storage account and resource group names
        System.Console.WriteLine(
            $"Storage account '{storageAccount.Data.Name}' created in resource group '{resourceGroup.Data.Name}'.");
    }
}

/*
Glossary

Variables (hold values that can change at runtime):

subscriptionId

resourceGroupName

storageAccountName

location

armClient

subscription

rgLro

resourceGroup

createParams

saLro

storageAccount

Functions / Methods (do work, can take arguments and return results):

Main → program entry point.

armClient.GetSubscriptionResource(...) → gets a subscription reference.

subscription.GetResourceGroups().CreateOrUpdateAsync(...) → creates/updates a resource group.

resourceGroup.GetStorageAccounts().CreateOrUpdateAsync(...) → creates/updates a storage account.

System.Console.WriteLine(...) → prints to console.

Definitions / Classes (blueprints for objects, or constructs from Azure SDK):

ArmClient

SubscriptionResource

ResourceGroupData

StorageAccountCreateOrUpdateContent

StorageSku

StorageSkuName (enum)

StorageKind (enum)

StorageAccountAccessTier (enum)

Parameters (values passed into functions/methods or constructors):

"95c52da9-50cf-4525-9f80-cee0ecbfe2be" → parameter for SubscriptionResource.CreateResourceIdentifier.

WaitUntil.Completed → parameter for CreateOrUpdateAsync (wait behavior).

resourceGroupName → parameter for resource group creation.

new ResourceGroupData(location) → parameter object with the region.

new StorageSku(StorageSkuName.StandardLrs) → parameter specifying SKU.

StorageKind.StorageV2 → parameter specifying account kind.

location → parameter specifying region for storage account.

storageAccountName → parameter for storage account creation.

createParams → parameter object containing storage account config.

*/