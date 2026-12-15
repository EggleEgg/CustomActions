using System;
using System.Collections.Generic;
using System.IO;
using Verse;

namespace CustomActions
{
    internal static class ActionsConfigIO
    {
        private const string ConfigSaveFolder = "CustomActions/Configs";
        private const string RootNodeName = "customActionsConfig";
        private const string ActionsNodeName = "actions";

        public static DirectoryInfo GetConfigDirectory()
        {
            var directory = new DirectoryInfo(Path.Combine(GenFilePaths.SaveDataFolderPath, ConfigSaveFolder));
            if (!directory.Exists)
                directory.Create();
            return directory;
        }

        public static IEnumerable<FileInfo> GetConfigFiles() => GetConfigDirectory().GetFiles("*.xml");

        private static FileInfo GetFile(string fileName) =>
            new FileInfo(Path.ChangeExtension(Path.Combine(GetConfigDirectory().FullName, fileName), "xml"));

        public static bool ExportToFile(CustomActionsGameComp component, string fileName)
        {
            try
            {
                FileInfo file = GetFile(fileName);
                SafeSaver.Save(file.FullName, RootNodeName, () =>
                {
                    ScribeMetaHeaderUtility.WriteMetaHeader();
                    Scribe_Deep.Look(ref component, ActionsNodeName);
                });
                return true;
            }
            catch (Exception exception)
            {
                Log.Error($"Unable to export custom actions to '{fileName}': {exception}");
                return false;
            }
        }

        public static bool ImportFromFile(CustomActionsGameComp component, string fileName)
        {
            try
            {
                FileInfo file = GetFile(fileName);
                if (!file.Exists)
                {
                    Log.Error($"Custom actions configuration file does not exist: {file.FullName}");
                    return false;
                }

                Scribe.loader.InitLoading(file.FullName);
                ScribeMetaHeaderUtility.LoadGameDataHeader(ScribeMetaHeaderUtility.ScribeHeaderMode.ModList, true);
                if (!Scribe.EnterNode(ActionsNodeName))
                {
                    Log.Error($"Unable to enter the '{ActionsNodeName}' node in custom actions configuration '{file.Name}'.");
                    return false;
                }

                component.ExposeData();
                Scribe.loader.FinalizeLoading();
                component.ResetRuntimeState();
                return true;
            }
            catch (Exception exception)
            {
                Log.Error($"Unable to import custom actions from '{fileName}': {exception}");
                return false;
            }
            finally
            {
                if (Scribe.mode != LoadSaveMode.Inactive)
                    Scribe.ForceStop();
            }
        }
    }
}
