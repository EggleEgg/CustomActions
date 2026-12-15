using System.Collections.Generic;
using System.IO;
using RimWorld;
using Verse;

namespace CustomActions
{
    internal abstract class Dialog_ActionsConfigFileList : Dialog_FileList
    {
        protected override void ReloadFiles()
        {
            files.Clear();
            foreach (FileInfo file in ActionsConfigIO.GetConfigFiles())
                files.Add(new SaveFileInfo(file));
        }
    }

    internal class Dialog_ExportActions : Dialog_ActionsConfigFileList
    {
        public Dialog_ExportActions()
        {
            interactButLabel = "CustomActions.Export".Translate();
        }

        protected override bool ShouldDoTypeInField => true;

        protected override void DoFileInteraction(string fileName)
        {
            fileName = GenFile.SanitizedFileName(fileName);
            if (ActionsConfigIO.ExportToFile(Current.Game.GetComponent<CustomActionsGameComp>(), fileName))
            {
                Messages.Message("CustomActions.ExportSuccess".Translate(), MessageTypeDefOf.SilentInput, false);
                Close();
            }
        }
    }

    internal class Dialog_ImportActions : Dialog_ActionsConfigFileList
    {
        public Dialog_ImportActions()
        {
            interactButLabel = "CustomActions.Import".Translate();
        }

        protected override void DoFileInteraction(string fileName)
        {
            if (ActionsConfigIO.ImportFromFile(Current.Game.GetComponent<CustomActionsGameComp>(), fileName))
            {
                Messages.Message("CustomActions.ImportSuccess".Translate(), MessageTypeDefOf.SilentInput, false);
                Close();
            }
        }
    }
}
