using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test

{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements )
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Selection selElement = uidoc.Selection;

            StringBuilder strTemp = new StringBuilder();
            foreach( Element eleId in selElement.GetElementIds())
            {
                Element elem = doc.GetElement(eleId);
                strTemp.AppendLine("Day la doi tuong " + elem.Category.Name);
                if (elem.Category.Name=="walls"|| elem.Category.Name== "structural columns"|| elem.Category.Name== "structural framing"||elem.Category.Name== "doors"|| elem.Category.Name== "windows")
                {
                    strTemp.AppendLine(getCoordinateString(elem));
                }

            }
            MessageBox.Show(strTemp.ToString() );
            return Result.Succeeded;
        }
       private string getCoordinateString (Element elem)
        {
            string position = "default";
            LocationPoint locationPoint = elem.Location as LocationPoint;
            if (locationPoint != null)
            {
                XYZ point = locationPoint.Point as XYZ;
                position = "Point" + point.ToString();
            }
            LocationCurve locationCurve = elem.Location as LocationCurve;
            if (locationCurve != null)
            {
                Line locationLine = locationCurve.Curve as Line;
                XYZ startPoint = locationLine.GetEndPoint(0);
                XYZ endPoint = locationLine.GetEndPoint(1);
                position = "start Point: "+ startPoint.ToString() + "\nEnd Point " + endPoint.ToString();

            }
            return position;
        }
    }
    

    
}
