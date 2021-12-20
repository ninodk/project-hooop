using System;

namespace Hooop.Services.Common
{
    public interface IStorageService
    {
        string StorageBaseUri { get; }
        Uri CreateUploadUri(string filename);
    }
}