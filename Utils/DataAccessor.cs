using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Globalization;
using System.Xml.XPath;
using Godot;
using Microsoft.Data.Sqlite;
using PC.Models;
using PC.Models.Interfaces;

namespace PC.Utils
{
    public class DataAccessor
    {
        private readonly string _connectionString;

        public DataAccessor(string connectionString)
        {
            _connectionString = connectionString;
        }
        
        /// <summary>
        /// Get a file by its id.
        /// </summary>
        /// <param name="id">The id of the folder to return.</param>
        /// <returns>An object of the folder with the given id./returns>
        public object GetFileById(int id)
        {
            // open a connection to the SQLite database
            using var connection = new SqliteConnection(_connectionString);
    
            connection.Open();

            // create a command to get the fs_file data and it's enough content info
            // to make a File<T> object
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT 
                    f.id, 
                    f.name, 
                    c.id AS content_id, 
                    t.name AS file_type_name,
                    t.extension AS file_type_extension,
                    t.id AS file_type_id,
                    t.is_text AS file_type_is_text
                FROM fs_files f 
                JOIN fs_content c ON f.fs_content_id = c.id
                JOIN fs_file_types t ON c.fs_file_types_id=t.id
                WHERE f.id = @id
            """;
            
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {

                int fileId ;
                string fileName;
                int contentId;
                string fileTypeName;
                string fileTypeExt;
                int fileTypeId;
                bool fileTypeIsText;

                fileId = reader.GetInt32(0);
                fileName = reader.GetString(1);
                contentId = reader.GetInt32(2);
                fileTypeName = reader.GetString(3);
                fileTypeExt = reader.GetString(4);
                fileTypeId = reader.GetInt32(5);
                fileTypeIsText = reader.GetBoolean(6);
                

                if (fileTypeIsText)
                {
                    File<string> file = new File<string>(fileId, fileName, fileTypeExt, fileTypeId, fileTypeName);
                    // get content
                    file.Content = GetFileContentById<string>(contentId, connection);
                    // get security
                    file.SecurityInfo = GetFileSecurityInfo(id, connection);
                    // get metadata
                    file.MetaData = GetMetaDataForFileId(id, connection);

                    connection.Close();
                    return file;
                }
                else
                {
                    connection.Close();
                    // TODO: handle non-string file types
                    return null;
                }
            }
            else
            {
                connection.Close();
                return null; // file not found
            }
            
        }

        /// <summary>
        /// Get a folder by its id.
        /// </summary>
        /// <param name="id">The id of the folder to return</param>
        /// <returns>An IFolder object of the folder with the given id, or null if the id isn't found.</returns>
        public IFolder GetFolderById(int id)
        {

            string name;
            bool isHidden;
            bool isDrive;

            using var connection = new SqliteConnection(_connectionString);
        
            connection.Open();
            // get all the info you need to make a folder
            
            using var command = connection.CreateCommand();

            // get folder info
            command.CommandText = """
                SELECT 
                    name, 
                    is_hidden, 
                    is_drive
                FROM
                    fs_folders
                WHERE
                    id=@id
            """;
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                name = reader.GetString(0);
                isHidden = reader.GetBoolean(1);
                isDrive = reader.GetBoolean(2);
            }
            else
            {
                connection.Close();
                return null; // folder not found
            }

            Folder folder = new Folder(id, name);
            folder.IsDrive = isDrive;
            folder.IsHidden = isHidden;

            // get info on containing files
            folder.Files = GetFilesInFolderId(id, connection);
            
            // get subfolder info
            //      this being any folder in fs_folders with it's parent id as the folder id
            folder.Folders = GetFoldersInFolderId(id, connection);

            // get metadata
            folder.MetaData = GetMetaDataForFolderId(id, connection);

            // get security
            folder.SecurityInfo = GetFolderSecurityInfo(id, connection);
            
            connection.Close();
            return folder;
        
        }

        /// <summary>
        /// Gets the root folders of the file system. Root folders are folders with no parent.
        /// </summary>
        /// <returns>A dictionary of the (int)folder id : (string)folder name.</returns>
        public Dictionary<int, string> GetRootFoldersIdName()
        {

            Dictionary<int, string> result = [];

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    id,
                    name
                FROM 
                    fs_folders
                WHERE
                    parent_folder_id is NULL
            """;

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                result[reader.GetInt16(0)] = reader.GetString(1);
            }

            reader.Close();
            connection.Close();

            return result;
        }

        /// <summary>
        /// Get all the usernames and ids in the system.
        /// </summary>
        /// <returns>A dictionary of (int)id : (string)username. </returns>
        public Dictionary<int, string> GetUsers()
        {
            
            Dictionary<int, string> result = new Dictionary<int, string>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    id,
                    username
                FROM
                    os_usr
            """;

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                result[reader.GetInt32(0)] = reader.GetString(1);
            }

            reader.Close();
            connection.Close();

            return result;
        }

        public Dictionary<int, string> GetMetaDataTypes()
        {
            Dictionary<int, string> result = new Dictionary<int, string>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    id,
                    name
                FROM
                    fs_meta_data_types
            """;

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                result[reader.GetInt32(0)] = reader.GetString(1);
            }

            reader.Close();
            connection.Close();

            return result;
        }
        

        // ======================================

        private static ISecurityInfo GetFolderSecurityInfo(int id, SqliteConnection connection)
        {
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    os_usr_id,
                    level
                FROM
                    fs_folders_security
                WHERE 
                    fs_folders_id = @id
            """;

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            ISecurityInfo securityInfo = new SecurityInfo();
            if (reader.Read())
            {
                securityInfo.HasSecurity = true;
                securityInfo.SecurityLevel = reader.GetInt16(1);
                securityInfo.UserId = reader.GetInt32(0);
            }
            else
            {
                securityInfo.HasSecurity = false;
            }

            reader.Close();

            return securityInfo;
        }

        private static List<IMetaData> GetMetaDataForFolderId(int id, SqliteConnection connection)
        {

            List<IMetaData> outputList = new List<IMetaData>();

            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    m.id,
                    mt.name,
                    m.value
                FROM 
                    fs_folders_meta_data m
                JOIN 
                    fs_meta_data_types mt ON m.fs_meta_data_types_id=mt.id
                WHERE 
                    m.fs_folders_id = @id
            """;

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                IMetaData metaData = new MetaData();

                metaData.Id = reader.GetInt32(0);
                metaData.Name = reader.GetString(1);
                metaData.Value = reader.GetString(2);

                outputList.Add(metaData);
            }
            
            reader.Close();

            return outputList;

        }

        private static List<FolderTemplate<IFolder>> GetFoldersInFolderId(int id, SqliteConnection connection)
        {
            List<FolderTemplate<IFolder>> outputList = new List<FolderTemplate<IFolder>>();

            using var command = connection.CreateCommand();

            // get all the folder id that have the parametr id as a parent_id

            command.CommandText ="""
                SELECT
                    id,
                    name,
                    is_hidden
                FROM
                    fs_folders
                WHERE
                    parent_folder_id=@id
            """;
            command.Parameters.AddWithValue("@id", id);

            // read that into a list to return
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int subId = reader.GetInt32(0);
                string name = reader.GetString(1);
                bool is_hidden = reader.GetBoolean(2);

                FolderTemplate<IFolder> folder = new FolderTemplate<IFolder>(subId, name, is_hidden);
                outputList.Add(folder);
            }

            reader.Close();

            return outputList;
        }

        private Resources.ResourceList GetFilesInFolderId(int id, SqliteConnection connection)
        {
            using var command = connection.CreateCommand();

            // get all the ids
            command.CommandText = """
                SELECT
                    fs_files_id
                FROM
                    fs_files_to_fs_folders
                WHERE
                    fs_folders_id=@id
            """;

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            List<int> fileIds = new List<int>();

            while (reader.Read())
            {
                fileIds.Add(reader.GetInt32(0));
            }

            reader.Close();

            // get each file from those ids

            Resources.ResourceList fileList = new Resources.ResourceList();

            foreach(int fileId in fileIds)
            {
                var file = GetFileById(fileId);
                fileList.AddResource(file);
            }

            return fileList;
        }

        private static IContent<T> GetFileContentById<T>(int contentId, SqliteConnection connection)
        {

            // for string
            if(typeof(T) == typeof(string))
            {
                using var command = connection.CreateCommand();
                command.CommandText = """
                    SELECT
                        tc.content
                    FROM
                        fs_content_to_fs_text_content c_t
                    JOIN
                        fs_text_content tc on tc.id=c_t.fs_text_content_id
                    WHERE
                        c_t.fs_content_id=@id
                """;

                command.Parameters.AddWithValue("@id", contentId);

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string content = reader.GetString(0);
            
                    return new Content<string>(0, content) as Content<T>;         
                }
                else
                {
                    return null;
                }

            }
            else // for other types
            {
                // TODO: logic for non-text content
                return null;
            }
            
        }

        private static ISecurityInfo GetFileSecurityInfo(int id, SqliteConnection connection)
        {
            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    os_usr_id,
                    level
                FROM
                    fs_files_security
                WHERE 
                    fs_files_id = @id
            """;

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            ISecurityInfo securityInfo = new SecurityInfo();
            if (reader.Read())
            {
                securityInfo.HasSecurity = true;
                securityInfo.SecurityLevel = reader.GetInt16(1);
                securityInfo.UserId = reader.GetInt32(0);
            }
            else
            {
                securityInfo.HasSecurity = false;
            }

            return securityInfo;
        }

        private static List<IMetaData> GetMetaDataForFileId(int id, SqliteConnection connection)
        {

            List<IMetaData> outputList = new List<IMetaData>();

            using var command = connection.CreateCommand();

            command.CommandText = """
                SELECT
                    m.id,
                    mt.name,
                    m.value
                FROM 
                    fs_meta_data m
                JOIN 
                    fs_meta_data_types mt ON m.fs_meta_data_types_id=mt.id
                WHERE 
                    m.fs_files_id = @id
            """;

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                IMetaData metaData = new MetaData();

                metaData.Id = reader.GetInt32(0);
                metaData.Name = reader.GetString(1);
                metaData.Value = reader.GetString(2);

                outputList.Add(metaData);
            }

            return outputList;
        }
    
    } // class
} // namespace