using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DF_Manager
{
    public static class ExcelHelper
    {
        public static void ExportEmployeesToExcel(List<DeviceEmployeeModel> employees, string filePath, string title)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
            sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
            sb.AppendLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");

            // تنسيقات الخلايا والألوان (Styles)
            sb.AppendLine(" <Styles>");
            sb.AppendLine("  <Style ss:ID=\"HeaderStyle\">");
            sb.AppendLine("   <Font ss:Bold=\"1\" ss:Color=\"#FFFFFF\" ss:Size=\"11\" ss:FontName=\"Segoe UI\"/>");
            sb.AppendLine("   <Interior ss:Color=\"#2C3E50\" ss:Pattern=\"Solid\"/>");
            sb.AppendLine("   <Alignment ss:Horizontal=\"Center\" ss:Vertical=\"Center\"/>");
            sb.AppendLine("   <Borders><Border ss:Position=\"Bottom\" ss:LineStyle=\"Continuous\" ss:Weight=\"1\" ss:Color=\"#000000\"/></Borders>");
            sb.AppendLine("  </Style>");

            sb.AppendLine("  <Style ss:ID=\"ActiveStyle\">");
            sb.AppendLine("   <Font ss:Color=\"#27AE60\" ss:Bold=\"1\" ss:FontName=\"Segoe UI\"/>");
            sb.AppendLine("   <Alignment ss:Horizontal=\"Center\" ss:Vertical=\"Center\"/>");
            sb.AppendLine("  </Style>");

            sb.AppendLine("  <Style ss:ID=\"InactiveStyle\">");
            sb.AppendLine("   <Font ss:Color=\"#C0392B\" ss:Bold=\"1\" ss:FontName=\"Segoe UI\"/>");
            sb.AppendLine("   <Alignment ss:Horizontal=\"Center\" ss:Vertical=\"Center\"/>");
            sb.AppendLine("  </Style>");

            sb.AppendLine("  <Style ss:ID=\"TextStyle\">");
            sb.AppendLine("   <Font ss:FontName=\"Segoe UI\" ss:Size=\"10\"/>");
            sb.AppendLine("   <Alignment ss:Horizontal=\"Right\" ss:Vertical=\"Center\"/>");
            sb.AppendLine("  </Style>");

            sb.AppendLine("  <Style ss:ID=\"CenterStyle\">");
            sb.AppendLine("   <Font ss:FontName=\"Segoe UI\" ss:Size=\"10\"/>");
            sb.AppendLine("   <Alignment ss:Horizontal=\"Center\" ss:Vertical=\"Center\"/>");
            sb.AppendLine("  </Style>");
            sb.AppendLine(" </Styles>");

            // ورقة العمل مع تفعيل اتجاه اليمين إلى اليسار (RTL)
            sb.AppendLine(" <Worksheet ss:Name=\"تقرير الموظفين\" ss:RightToLeft=\"1\">");
            sb.AppendLine("  <Table>");

            // أحجام الأعمدة
            sb.AppendLine("   <Column ss:Width=\"100\"/>"); // الرقم الوظيفي
            sb.AppendLine("   <Column ss:Width=\"220\"/>"); // الاسم
            sb.AppendLine("   <Column ss:Width=\"100\"/>"); // عدد البصمات
            sb.AppendLine("   <Column ss:Width=\"110\"/>"); // حركات الفترة
            sb.AppendLine("   <Column ss:Width=\"150\"/>"); // آخر حركة
            sb.AppendLine("   <Column ss:Width=\"90\"/>");  // الحالة
            sb.AppendLine("   <Column ss:Width=\"140\"/>"); // حالة قيد الموارد

            // صف الترويسة (Header)
            sb.AppendLine("   <Row ss:Height=\"28\">");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">الرقم الوظيفي</Data></Cell>");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">اسم الموظف (HR)</Data></Cell>");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">عدد البصمات</Data></Cell>");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">حركات الفترة</Data></Cell>");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">تاريخ آخر حركة</Data></Cell>");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">الحالة</Data></Cell>");
            sb.AppendLine("    <Cell ss:StyleID=\"HeaderStyle\"><Data ss:Type=\"String\">نظام الموارد البشرية</Data></Cell>");
            sb.AppendLine("   </Row>");

            // صفوف البيانات
            foreach (var emp in employees)
            {
                string statusStyle = emp.IsActive ? "ActiveStyle" : "InactiveStyle";
                string lastPunchStr = emp.LastPunchTime.HasValue ? emp.LastPunchTime.Value.ToString("yyyy-MM-dd HH:mm") : "لا توجد حركات";
                string hrStatus = emp.ExistsInHR ? "مسجل" : "غير موجود في SQL";

                sb.AppendLine("   <Row ss:Height=\"20\">");
                sb.AppendLine($"    <Cell ss:StyleID=\"CenterStyle\"><Data ss:Type=\"String\">{emp.EnrollNumber}</Data></Cell>");
                sb.AppendLine($"    <Cell ss:StyleID=\"TextStyle\"><Data ss:Type=\"String\">{emp.EmployeeName}</Data></Cell>");
                sb.AppendLine($"    <Cell ss:StyleID=\"CenterStyle\"><Data ss:Type=\"Number\">{emp.FingerprintCount}</Data></Cell>");
                sb.AppendLine($"    <Cell ss:StyleID=\"CenterStyle\"><Data ss:Type=\"Number\">{emp.PunchCountInPeriod}</Data></Cell>");
                sb.AppendLine($"    <Cell ss:StyleID=\"CenterStyle\"><Data ss:Type=\"String\">{lastPunchStr}</Data></Cell>");
                sb.AppendLine($"    <Cell ss:StyleID=\"{statusStyle}\"><Data ss:Type=\"String\">{emp.StatusText}</Data></Cell>");
                sb.AppendLine($"    <Cell ss:StyleID=\"CenterStyle\"><Data ss:Type=\"String\">{hrStatus}</Data></Cell>");
                sb.AppendLine("   </Row>");
            }

            sb.AppendLine("  </Table>");
            sb.AppendLine(" </Worksheet>");
            sb.AppendLine("</Workbook>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}