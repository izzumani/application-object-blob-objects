using Azure.Identity;
using Azure.Storage.Blobs;


string containerName="data";
string fileName="script01.ps1";
string path=@"C:\tmp4\script01.ps1";
string tenantId="<TENANT ID>";
string clientId="<CLIENT ID>";
string secret="<CLIENT SECRET>";
string storageAccountName="<STORAGE ACCOUNTNAME>";
string blobUri=$"https://{storageAccountName}.blob.core.windows.net/{containerName}/{fileName}";


ClientSecretCredential clientSecretCredential=new ClientSecretCredential(tenantId,clientId,secret);
BlobClient blobClient= new BlobClient(new Uri(blobUri),clientSecretCredential);

await blobClient.DownloadToAsync(path);


