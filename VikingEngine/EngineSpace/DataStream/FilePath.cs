using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using VikingEngine.PJ;
using VikingEngine.Voxels;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace VikingEngine.DataStream
{
    public struct FilePath
    {
        public static readonly char Dir = System.IO.Path.DirectorySeparatorChar;

        public static readonly string StorageFolderName =
#if PJ
                "PartyJousting";    
#elif CCG
                "PickHero";
#elif DSS
                "DSS_war_storage"
#if DEBUG
 + "_DEBUG";
#else
;
#endif

#elif TOGG
                "TowardsGoldAndGlory"; 
#else
                "Lootfest";
#endif

        public string LocalDirectoryPath;
        public string FileName;
        /// <remark>
        /// set to null if the path is exact (ex: when path is searched)
        /// </remark>
        public string FileEnd; //must include "."
        //public bool Storage;
        public bool Content
        {
            get { return pathArea == FilePathArea.Content; }
        }
        public bool Storage
        {
            get { return pathArea == FilePathArea.Storage; }
        }
        public FilePathArea pathArea;

        public int NumVersionsStacking; //normally one
        public bool UseTimeMark;

        public FilePath()
        { }
        public FilePath(string directoryPath)
            : this(directoryPath, null, null, FilePathArea.DirectPath, 1, true)
        { }

        public FilePath(string directoryPath, string fileName, string fileEnd)
            : this(directoryPath, fileName, fileEnd, FilePathArea.Storage, 1, true)
        { }

        public FilePath(string directoryPath, string fileName, string fileEnd, FilePathArea pathArea)
            : this(directoryPath, fileName, fileEnd, pathArea, 1, true)
        { }
        public FilePath(string directoryPath, string fileName, string fileEnd, FilePathArea pathArea, bool useVersionNumber)
            : this(directoryPath, fileName, fileEnd, pathArea, 1, useVersionNumber)
        { }

        public FilePath(string directoryPath, string fileName, string fileEnd, FilePathArea pathArea, int numVersions, bool useVersionNumber)
        {
            this.UseTimeMark = useVersionNumber;
            LocalDirectoryPath = directoryPath; FileName = fileName; FileEnd = fileEnd; this.pathArea = pathArea; NumVersionsStacking = numVersions;
        }

        public FilePath(string directoryPath, string fileName, string fileEnd, bool storage)
            : this(directoryPath, fileName, fileEnd, storage, 1, true)
        { }
        public FilePath(string directoryPath, string fileName, string fileEnd, bool storage, bool useVersionNumber)
            : this(directoryPath, fileName, fileEnd, storage, 1, useVersionNumber)
        { }

        public FilePath(string directoryPath, string fileName, string fileEnd, bool storage, int numVersions, bool useVersionNumber)
        {
            this.UseTimeMark = useVersionNumber;
            LocalDirectoryPath = directoryPath; FileName = fileName; FileEnd = fileEnd; this.pathArea = storage ? FilePathArea.Storage : FilePathArea.Content; NumVersionsStacking = numVersions;
        }

        public string CompletePath(bool save)
        {
            if (FileEnd == null)
            {
                return FileName;
            }
            else if (UseTimeMark && save)
            {
                string dir = CompleteDirectory;
                if (CompleteDirectory != TextLib.EmptyString)
                    dir += Dir;
                return dir + FileName + FileToDiskManager.FileTimeMark() + FileEnd;
            }
            else
            {
                string dir = CompleteDirectory;
                if (CompleteDirectory != TextLib.EmptyString)
                    dir += Dir;
                return dir + FileName + FileEnd;
            }
        }

        //public string CompleteLocalPath(bool save)
        //{
        //    string folder;
        //    if (TextLib.HasValue(LocalDirectoryPath))
        //    {
        //        folder = LocalDirectoryPath + Dir;
        //    }
        //    else
        //    {
        //        folder = "";
        //    }
            
        //    return folder + FileName + FileEnd;
        //}

        public string CompleteDirectory
        {
            get
            {
                string result;
                
                switch (pathArea)
                {
                    case FilePathArea.Storage:
                        result = StorageDirectory();
                        break;
                    case FilePathArea.Content:
                        result = Engine.LoadContent.Content.RootDirectory;
                        break;
                    case FilePathArea.DirectPath:
                        return LocalDirectoryPath;

                    default:
                        throw new ArgumentOutOfRangeException("FilePathArea not handled: " + pathArea.ToString());
                }

                if (TextLib.HasValue(LocalDirectoryPath))
                {
                    if (TextLib.IsEmpty(result))
                        result = LocalDirectoryPath;
                    else
                        result += Dir + LocalDirectoryPath;
                }
#if DEBUG 
                if (result == "\\")
                    throw new Exception();
#endif
                return result;
            }
        }

        public void CreateDirectory()
        {
            Directory.CreateDirectory(CompleteDirectory);
        }
        /// <summary>
        /// Must be storage path
        /// </summary>
        public static FilePath FromString(string fullpath)
        {
            FilePath result = new FilePath() { pathArea = FilePathArea.Storage };
            var fileNameAndEnd = Path.GetFileName(fullpath).Split('.');
            result.FileName = fileNameAndEnd[0];
            result.FileEnd = "." + fileNameAndEnd[1];

            var dirL = StorageDirectory().Length + 1;
            result.LocalDirectoryPath = fullpath.Substring(dirL, fullpath.Length - dirL);
            result.LocalDirectoryPath = result.LocalDirectoryPath.Substring(0, result.LocalDirectoryPath.Length - result.FileName.Length - result.FileEnd.Length);
            return result;
        }
        

        public static string StorageDirectory()
        {
#if PCGAME
            if (OperatingSystem.IsAndroid() || OperatingSystem.IsIOS())
            {
                if (!string.IsNullOrEmpty(Config.PcStoragePath))
                {
                    return Config.PcStoragePath;
                }

                var androidPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    StorageFolderName);
                Directory.CreateDirectory(androidPath);

                return androidPath;
            }
            //if (PlatformSettings.ReleaseBuild && PlatformSettings.PC_platform)
            //{               
                return Config.PcStoragePath;
            //}
            //else
            //{
            //    return Directory.GetCurrentDirectory();
            //}
#else
            return TextLib.EmptyString; 
#endif
        }
        
        public static void InitStorage()
        {
            Directory.CreateDirectory(StorageDirectory());
        }

        public static string CreateStorageFolder(string name)
        {
            try
            {
                string newDir = StorageDirectory() + Dir + name;
                Directory.CreateDirectory(newDir);
                return newDir;
            }
            catch (Exception e)
            {
                Debug.LogError("CreateFolder, " + e.Message);
                return "";
            }
        }

        public string[] listFilesInDir()
        {
            if (pathArea == FilePathArea.Content)
            {
                return DataLib.SaveLoad.FilesInContentDir(LocalDirectoryPath);
            }
            else
            {

                return FileToDiskManager.SearchFilesInStorageDir(this, true);
            }
        }
        public static List<FilePath> ListFilesInStorageDir2(FilePath searchPattern)
        {
            List<FilePath> list = new List<FilePath>();

            var directory = searchPattern.CompleteDirectory;
            if (Directory.Exists(directory))
            {
                var files = System.IO.Directory.GetFiles(directory, "*", SearchOption.AllDirectories);
                
                foreach (var f in files)
                {
                    if (string.CompareOrdinal(searchPattern.FileEnd, 0, f, f.Length - searchPattern.FileEnd.Length, searchPattern.FileEnd.Length) == 0)
                    {
                        list.Add(FilePath.FromString(f));
                    }
                }                
            }

            return list;
        }

        public void FindWorkshopFile(string fileEnd)
        { 
            this.FileEnd = fileEnd;
            if (Directory.Exists(LocalDirectoryPath))
            {
                string filePath = Directory.EnumerateFiles(LocalDirectoryPath, $"*{fileEnd}").FirstOrDefault();
                if (string.IsNullOrEmpty(filePath))
                {
                    FileName = null;
                }
                else
                {
                    var fileNameAndEnd = Path.GetFileName(filePath).Split('.');
                    FileName = fileNameAndEnd[0];
                }
            }
        }

        public void CheckFileLength()
        {
            const int MaxFileLength = 250;
            if (FileName.Length + 4 > MaxFileLength)
                throw new Exception("To long file name: " + this.ToString());
        }
        public override string ToString()
        {
            return FileName + FileEnd;
        }

        public string NameAndEnd()
        {
            return FileName + FileEnd;
        }

        public bool Exists()
        {
            return DataStream.FileToDiskManager.FileExists(this);
        }

        public static string SanitizeFileName(string fileName)
        {
            // Replace invalid characters with an underscore
            char[] invalidChars = Path.GetInvalidFileNameChars();
            foreach (char c in invalidChars)
            {
                fileName = fileName.Replace(c, '□');
            }

            return fileName;
        }

        public string searchPattern()
        {
            return "*" + FileEnd;
        }
    }
    

    public enum FilePathArea
    {
        Storage,
        Content,
        DirectPath,

    }
}
