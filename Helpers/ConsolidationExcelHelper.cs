using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using DF_Manager.Models;

namespace DF_Manager.Helpers
{
    /// <summary>
    /// أداة مساعدة لتصدير واستيراد بيانات ومطابقات البصمات عبر ملفات Excel (.xlsx)
    /// </summary>
    public static class ConsolidationExcelHelper
    {
        /// <summary>
        /// تصدير المستخدمين المحددين مع قوالب البصمات العشرة إلى ملف Excel شامل
        /// </summary>
        public static void ExportConsolidationToExcel(List<DeviceEmployeeModel> employees, string filePath)
        {
            if (employees == null || string.IsNullOrEmpty(filePath)) return;

            using (var workbook = new XLWorkbook())
            {
                var wsUsers = workbook.Worksheets.Add("المستخدمين والبصمات");
                wsUsers.RightToLeft = true;

                string[] headers = new string[]
                {
                    "الرقم الوظيفي",
                    "اسم المستخدم على الجهاز",
                    "اسم الموظف في نظام الموارد البشرية",
                    "كود الصلاحية",
                    "نوع الصلاحية",
                    "كلمة المرور",
                    "رقم البطاقة",
                    "حالة التفعيل",
                    "عدد البصمات",
                    "تاريخ آخر حركة",
                    "مدة عدم النشاط",
                    "قالب بصمة 0", "قالب بصمة 1", "قالب بصمة 2", "قالب بصمة 3", "قالب بصمة 4",
                    "قالب بصمة 5", "قالب بصمة 6", "قالب بصمة 7", "قالب بصمة 8", "قالب بصمة 9"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = wsUsers.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontName = "Tahoma";
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 41, 59);
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                int rowIdx = 2;
                foreach (var emp in employees)
                {
                    wsUsers.Cell(rowIdx, 1).SetValue(emp.EnrollNumber);
                    wsUsers.Cell(rowIdx, 2).SetValue(emp.NameOnDevice ?? "");
                    wsUsers.Cell(rowIdx, 3).SetValue(emp.EmployeeName ?? "");
                    wsUsers.Cell(rowIdx, 4).SetValue(emp.Privilege);
                    wsUsers.Cell(rowIdx, 5).SetValue(emp.PrivilegeText);
                    wsUsers.Cell(rowIdx, 6).SetValue(emp.Password ?? "");
                    wsUsers.Cell(rowIdx, 7).SetValue(emp.CardNumber ?? "");
                    wsUsers.Cell(rowIdx, 8).SetValue(emp.IsEnabled ? "مفعل" : "معطل");
                    wsUsers.Cell(rowIdx, 9).SetValue(emp.FingerprintCount);
                    wsUsers.Cell(rowIdx, 10).SetValue(emp.LastPunchTime.HasValue ? emp.LastPunchTime.Value.ToString("yyyy/MM/dd HH:mm") : "لا يوجد");
                    wsUsers.Cell(rowIdx, 11).SetValue(emp.StatusText ?? "");

                    for (int finger = 0; finger < 10; finger++)
                    {
                        string template = emp.FingerprintTemplates != null && emp.FingerprintTemplates.ContainsKey(finger)
                            ? emp.FingerprintTemplates[finger]
                            : "";
                        wsUsers.Cell(rowIdx, 12 + finger).SetValue(template);
                    }

                    rowIdx++;
                }

                wsUsers.Columns().AdjustToContents();
                if (wsUsers.RangeUsed() != null)
                {
                    wsUsers.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    wsUsers.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    wsUsers.RangeUsed().Style.Border.OutsideBorderColor = XLColor.FromArgb(203, 213, 225);
                    wsUsers.RangeUsed().Style.Border.InsideBorderColor = XLColor.FromArgb(226, 232, 240);
                }

                workbook.SaveAs(filePath);
            }
        }

        /// <summary>
        /// استيراد المستخدمين وقوالب بصماتهم من ملف Excel
        /// </summary>
        public static List<DeviceEmployeeModel> ImportEmployeesFromExcel(string filePath)
        {
            var list = new List<DeviceEmployeeModel>();
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath)) return list;

            using (var workbook = new XLWorkbook(filePath))
            {
                var ws = workbook.Worksheets.FirstOrDefault();
                if (ws == null) return list;

                var rows = ws.RangeUsed().RowsUsed().Skip(1).ToList();

                foreach (var row in rows)
                {
                    string enroll = row.Cell(1).GetString().Trim();
                    if (string.IsNullOrEmpty(enroll)) continue;

                    string devName = row.Cell(2).GetString().Trim();
                    string hrName = row.Cell(3).GetString().Trim();

                    int privilege = 0;
                    int.TryParse(row.Cell(4).GetString().Trim(), out privilege);

                    string pwd = row.Cell(6).GetString().Trim();
                    string card = row.Cell(7).GetString().Trim();
                    string enabledStr = row.Cell(8).GetString().Trim();
                    bool isEnabled = (enabledStr != "معطل");

                    Dictionary<int, string> templates = new Dictionary<int, string>();
                    int fpCount = 0;

                    for (int finger = 0; finger < 10; finger++)
                    {
                        string tmp = row.Cell(12 + finger).GetString().Trim();
                        if (!string.IsNullOrEmpty(tmp))
                        {
                            templates[finger] = tmp;
                            fpCount++;
                        }
                    }

                    list.Add(new DeviceEmployeeModel
                    {
                        IsSelected = false,
                        EnrollNumber = enroll,
                        NameOnDevice = devName,
                        EmployeeName = hrName,
                        Privilege = privilege,
                        Password = pwd,
                        CardNumber = card,
                        IsEnabled = isEnabled,
                        FingerprintCount = fpCount,
                        StatusText = "مستورد من Excel",
                        FingerprintTemplates = templates
                    });
                }
            }

            return list;
        }
    }
}
