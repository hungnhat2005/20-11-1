using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Parameter = Autodesk.Revit.DB.Parameter;

namespace test

{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Autodesk.Revit.UI.Selection.Selection selElment = uidoc.Selection;
            Transaction trans = new Transaction(doc);
            trans.Start("instance binding");
            //create new parameter file
            FileStream fileStream = File.Create("D:\\ShareParameter.txt");
            fileStream.Close();
            //bind the file to BIM model
            doc.Application.SharedParametersFilename = "D:\\ShareParameter.txt";
            DefinitionFile defFile = doc.Application.OpenSharedParameterFile();
            bool bindResult = SetNewParameterToTypeWall(uidoc.Application, defFile);
            //call the method to add new parameter
            if (bindResult == true)
                MessageBox.Show("Successfully add the new parameter \"ElementID\" by instance binding!");
            trans.Commit();

            Transaction trans2 = new Transaction(doc);
            trans2.Start("set values for parameters");
            int k = 1;
            foreach (ElementId eleId in selElment.GetElementIds())
            {
                Element ele = doc.GetElement(eleId);
                this.setMark(k, eleId, doc);
                k++;
            }
            trans2.Commit();
            MessageBox.Show("Set dữ liệu thành công");
            return Result.Succeeded;
        }


        public void setMark(int k, ElementId eleId, Document doc)
        {
            string message = eleId.ToString();
            Element ele = doc.GetElement(eleId);

            String x1 = "", y1 = "", z1 = "", x2 = "", y2 = "", z2 = "";
            LocationCurve locCurve = ele.Location as LocationCurve;
            LocationPoint locPoint = ele.Location as LocationPoint;

            if (locCurve != null)
            {
                XYZ p1 = locCurve.Curve.GetEndPoint(0);
                XYZ p2 = locCurve.Curve.GetEndPoint(1);
                x1 = p1.X.ToString();
                y1 = p1.Y.ToString();
                z1 = p1.Z.ToString();

                x2 = p2.X.ToString();
                y2 = p2.Y.ToString();
                z2 = p2.Z.ToString();
            }

            else if (locPoint != null)
            {
                XYZ p1 = locPoint.Point;
                x1 = p1.X.ToString();
                y1 = p1.Y.ToString();
                z1 = p1.Z.ToString();


            }

            foreach (Parameter para in ele.Parameters)
            {
                try
                {
                    if (para.Definition.Name == "ElementID") para.Set(message);
                    else if (para.Definition.Name == "Position_X1") para.Set(x1);   // <-- THÊM
                    else if (para.Definition.Name == "Position_Y1") para.Set(y1);
                    else if (para.Definition.Name == "Position_Z1") para.Set(z1);
                    else if (para.Definition.Name == "Position_X2") para.Set(x2);
                    else if (para.Definition.Name == "Position_Y2") para.Set(y2);
                    else if (para.Definition.Name == "Position_Z2") para.Set(z2);
                }
                catch (Exception ex) { }
            }
        }

        public bool SetNewParameterToTypeWall(UIApplication app, DefinitionFile myDefinitionFile)
        {
            // Create a new group in the shared parameters file
            DefinitionGroups myGroups = myDefinitionFile.Groups;
            DefinitionGroup myGroup = myGroups.Create("Revit API Course");
            // Create a category set and insert category of wall to it
            CategorySet myCategories = app.Application.Create.NewCategorySet();
            // Use BuiltInCategory to get category of wall
            Category myCategory = Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Walls);
            myCategories.Insert(myCategory);//add wall into the group. Of course, you can add multiple categories
            myCategories.Insert(Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_StructuralColumns));
            myCategories.Insert(Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Columns));
            myCategories.Insert(Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_StructuralFraming));
            myCategories.Insert(Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Floors));
            myCategories.Insert(Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Doors));
            myCategories.Insert(Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Windows));
            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);
            // Get the BingdingMap of current document.
            BindingMap bindingMap = app.ActiveUIDocument.Document.ParameterBindings;

            string[] paramNames = { "ElementID", "Position_X1", "Position_Y1", "Position_Z1",
                    "Position_X2", "Position_Y2", "Position_Z2" };

            bool typeBindOK = true;
            foreach (string name in paramNames)
            {
                // Create a type definition
                ExternalDefinitionCreationOptions option = new ExternalDefinitionCreationOptions(name, SpecTypeId.String.Text);
                Definition myDefinition = myGroup.Definitions.Create(option);
                //Bind the definitions to the document
                bool ok = bindingMap.Insert(myDefinition, instanceBinding, GroupTypeId.Text);
                if (!ok) typeBindOK = false;
            }
            return typeBindOK;
        }
    }
    

    
}
