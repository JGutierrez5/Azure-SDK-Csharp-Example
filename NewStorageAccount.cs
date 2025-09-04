/*using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Storage;
using Azure.ResourceManager.Storage.Models;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string subscriptionId = "95c52da9-50cf-4525-9f80-cee0ecbfe2be"; // Replace with your Azure Subscription ID
        string resourceGroupName = "my-sdk-rg";
        string storageAccountName = "HW245lab"; // must be globally unique
        string location = "eastus";

        // Authenticate
        var armClient = new ArmClient(new DefaultAzureCredential());

        // Get Subscription
        SubscriptionResource subscription = await armClient.GetDefaultSubscriptionAsync();

        // Create Resource Group
        Console.WriteLine("Creating Resource Group...");
        var rgLro = await subscription.GetResourceGroups().CreateOrUpdateAsync(
            WaitUntil.Completed,
            resourceGroupName,
            new ResourceGroupData(location)
        );
        var resourceGroup = rgLro.Value;

        // Prepare Storage Account configuration
        Console.WriteLine("Creating Storage Account...");
        var storageParams = new StorageAccountCreateOrUpdateContent(
            new StorageSku(StorageSkuName.StandardLRS),
            StorageKind.StorageV2,
            location
        )
        {
            AccessTier = StorageAccountAccessTier.Hot
        };

        // Create Storage Account
        var storageLro = await resourceGroup.GetStorageAccounts().CreateOrUpdateAsync(
            WaitUntil.Completed,
            storageAccountName,
            storageParams
        );

        var storageAccount = storageLro.Value;

        Console.WriteLine($"Storage account '{storageAccount.Data.Name}' created in resource group '{resourceGroup.Data.Name}'.");
    }
}*/
