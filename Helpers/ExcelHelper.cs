using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace DF_Manager.Helpers
{
    public static class ExcelHelper
    {
        /// <summary>
        /// تصدير محتويات أي DataGridView إلى ملف Excel أصلي (.xlsx) منسق بالكامل
        /// </summary>
        /// <param name="filePath">
        /// مسار الحفظ الجاهز. عند تمريره لن تظهر نافذة حفظ إضافية.
        /// </param>
        public static bool ExportGridToExcel(DataGridView grid, string defaultFileName, string sheetName, out string errorMessage, string filePath = null)
        {
            errorMessage = string.Empty;

            if (grid == null || grid.Rows.Count == 0)
            {
                errorMessage = "لا توجد بيانات متاحة في الجدول لتصديرها.";
                return false;
            }

            // فحص وجود عمود تحديد (Check/Select) لتصدير المحدد فقط، أو تصدير المعروض كاملاً
            string checkColName = grid.Columns.Contains("colSelect") ? "colSelect" : (grid.Columns.Contains("colCheck") ? "colCheck" : null);

            var rowsToExport = grid.Rows.Cast<DataGridViewRow>()
                .Where(r => r.Visible && (checkColName != null ? Convert.ToBoolean(r.Cells[checkColName].Value) == true : true))
                .ToList();

            if (checkColName != null && rowsToExport.Count == 0)
            {
                var ask = MessageBox.Show("لم تقم بتحديد أي سجل عبر مربع التحديد!\nهل تريد تصدير كافة السجلات المعروضة في الجدول حالياً؟",
                                          "تصدير البيانات", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask == DialogResult.Yes)
                {
                    rowsToExport = grid.Rows.Cast<DataGridViewRow>().Where(r => r.Visible).ToList();
                }
                else
                {
                    return false;
                }
            }

            // إذا لم يُمرَّر مسار جاهز، نطلب من المستخدم اختيار مكان الحفظ
            string targetPath = filePath;
            if (string.IsNullOrWhiteSpace(targetPath))
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "ملف إكسل مقروء (*.xlsx)|*.xlsx";
                    sfd.FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                    if (sfd.ShowDialog() != DialogResult.OK)
                        return false;

                    targetPath = sfd.FileName;
                }
            }

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add(string.IsNullOrWhiteSpace(sheetName) ? "البيانات" : sheetName);
                    ws.RightToLeft = true; // اتجاه عربي سليم

                    // 1. عناوين الأعمدة
                    int colIndex = 1;
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        if (grid.Columns[i].Visible && !(grid.Columns[i] is DataGridViewCheckBoxColumn))
                        {
                            var cell = ws.Cell(1, colIndex);
                            cell.Value = grid.Columns[i].HeaderText;
                            cell.Style.Font.Bold = true;
                            cell.Style.Font.FontName = "Tahoma";
                            cell.Style.Font.FontSize = 10;
                            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 41, 59); // كحلي احترافي
                            cell.Style.Font.FontColor = XLColor.White;
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            colIndex++;
                        }
                    }

                    // 2. كتابة البيانات
                    for (int r = 0; r < rowsToExport.Count; r++)
                    {
                        colIndex = 1;
                        for (int c = 0; c < grid.Columns.Count; c++)
                        {
                            if (grid.Columns[c].Visible && !(grid.Columns[c] is DataGridViewCheckBoxColumn))
                            {
                                var cell = ws.Cell(r + 2, colIndex);
                                string val = rowsToExport[r].Cells[c].Value?.ToString() ?? "";

                                // ضبط التنسيق كنص لحماية الأرقام الوظيفية والتواريخ
                                cell.Style.NumberFormat.Format = "@";
                                cell.Value = val;

                                cell.Style.Font.FontName = "Tahoma";
                                cell.Style.Font.FontSize = 9.5;
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                colIndex++;
                            }
                        }
                    }

                    // 3. ضبط الحدود وعرض الأعمدة
                    ws.Columns().AdjustToContents();
                    ws.Row(1).Height = 26;

                    if (ws.RangeUsed() != null)
                    {
                        ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        ws.RangeUsed().Style.Border.OutsideBorderColor = XLColor.FromArgb(203, 213, 225);
                        ws.RangeUsed().Style.Border.InsideBorderColor = XLColor.FromArgb(226, 232, 240);
                    }

                    workbook.SaveAs(targetPath);
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}