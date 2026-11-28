using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Manishee
{
    public class GoogleDriveOAuth
    {
        private readonly string _credentialsFile;
        private readonly string _folderId;

        public GoogleDriveOAuth(
            string credentialsFile,
            string folderId)
        {
            _credentialsFile = credentialsFile;
            _folderId = folderId;
        }

        public async Task<string> UploadFileAsync(
            string filePath)
        {
            if (!File.Exists(_credentialsFile))
            {
                throw new FileNotFoundException(
                    "Google credentials file not found.",
                    _credentialsFile);
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "Backup file not found.",
                    filePath);
            }

            // ============================================
            // GOOGLE AUTHENTICATION
            // ============================================

            UserCredential credential;

            using (FileStream stream =
                new FileStream(
                    _credentialsFile,
                    FileMode.Open,
                    FileAccess.Read))
            {
                credential =
                    await GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets
                            .FromStream(stream)
                            .Secrets,

                        new[]
                        {
                        DriveService.Scope.DriveFile
                        },

                        "user",

                        CancellationToken.None,

                        new FileDataStore(
                            Path.Combine(
                                AppDomain.CurrentDomain.BaseDirectory,
                                "GoogleToken"))
                    );
            }

            // ============================================
            // CREATE DRIVE SERVICE
            // ============================================

            DriveService service =
                new DriveService(
                    new BaseClientService.Initializer
                    {
                        HttpClientInitializer = credential,

                        ApplicationName =
                            "Manishee Backup"
                    });

            // ============================================
            // FILE INFORMATION
            // ============================================

            string fileName =
                Path.GetFileName(filePath);

            var fileMetadata =
                new Google.Apis.Drive.v3.Data.File
                {
                    Name = fileName,

                    Parents =
                        new[]
                        {
                        _folderId
                        }
                };

            // ============================================
            // UPLOAD
            // ============================================

            FilesResource.CreateMediaUpload upload;

            using (FileStream stream =
                new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read))
            {
                upload =
                    service.Files.Create(
                        fileMetadata,
                        stream,
                        "application/octet-stream");

                upload.Fields =
                    "id, name, webViewLink";

                await upload.UploadAsync();
            }

            // ============================================
            // CHECK RESULT
            // ============================================

            if (upload.ResponseBody == null)
            {
                throw new Exception(
                    "Google Drive upload failed.");
            }

            return
                "Backup uploaded successfully";
        }
    }
}
