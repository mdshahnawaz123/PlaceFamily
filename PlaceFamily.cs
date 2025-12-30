using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.WindowsAPICodePack.Dialogs;
using System;

namespace PlaceFamily
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class PlaceFamily : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            var uidoc = commandData.Application.ActiveUIDocument;
            var doc = uidoc.Document;
            try
            {
                string selectedFolder;

                using (var dialog = new CommonOpenFileDialog())
                {
                    dialog.IsFolderPicker = false;
                    dialog.Title = "Select a CSV or Excel";
                    dialog.Filters.Add(new CommonFileDialogFilter("Select CSV file", "*.csv;*.xlsx;*.xls"));
                    dialog.Filters.Add(new CommonFileDialogFilter("All Files", "*.*"));

                    if (dialog.ShowDialog() != CommonFileDialogResult.Ok)
                    {
                        return Result.Cancelled;
                    }

                    selectedFolder = dialog.FileName;
                }

                // Temporary confirmation (remove later)
                Autodesk.Revit.UI.TaskDialog.Show("Folder Selected", selectedFolder);

                // TODO:
                // - Load families from folder
                // - Place instances
                // - Start Transaction when modifying the document

                using(Transaction tx = new Transaction(doc,""))
                {
                    tx.Start();


                    tx.Commit();
                }

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
