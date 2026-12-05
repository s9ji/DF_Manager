using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace DF_Manager.Helpers
{
    /// <summary>
    /// فئة مساعدة لتوليد وإدارة أيقونات الشاشات والأزرار بجودة ورسوميات عصرية عالية
    /// </summary>
    public static class IconHelper
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        #region أيقونات الشاشات والنوافذ (Form Icons)

        /// <summary>
        /// أيقونة التطبيق الرئيسية (درع بصمة أمان احترافي)
        /// </summary>
        public static Icon GetMainAppIcon()
        {
            return CreateCustomIcon(Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 59), (g, size) =>
            {
                // درع أمان أزرق
                using (GraphicsPath shield = new GraphicsPath())
                {
                    shield.AddArc(6, 4, 20, 10, 180, 180);
                    shield.AddLine(26, 9, 26, 17);
                    shield.AddBezier(26, 17, 24, 25, 16, 28, 16, 29);
                    shield.AddBezier(16, 29, 8, 25, 6, 17, 6, 17);
                    shield.CloseFigure();

                    using (LinearGradientBrush brush = new LinearGradientBrush(new Point(6, 4), new Point(26, 29),
                        Color.FromArgb(37, 99, 235), Color.FromArgb(14, 165, 233)))
                    {
                        g.FillPath(brush, shield);
                    }
                }

                // أقواس البصمة المركزية
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 12, 10, 8, 8, 200, 140);
                    g.DrawArc(pen, 10, 13, 12, 10, 190, 160);
                    g.DrawArc(pen, 13, 17, 6, 7, 180, 180);
                }
            });
        }

        /// <summary>
        /// أيقونة شاشة مطابقة وقوالب البصمات (بصمة خضراء وسحابة ترحيل)
        /// </summary>
        public static Icon GetConsolidationIcon()
        {
            return CreateCustomIcon(Color.FromArgb(6, 78, 59), Color.FromArgb(5, 150, 105), (g, size) =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 10, 6, 12, 12, 190, 160);
                    g.DrawArc(pen, 8, 10, 16, 14, 190, 160);
                    g.DrawArc(pen, 12, 15, 8, 9, 180, 180);
                    g.DrawLine(pen, 16, 18, 16, 24);
                }

                // سهم نقل سفلي
                using (Pen arrowPen = new Pen(Color.FromArgb(110, 231, 183), 2.2f))
                {
                    arrowPen.StartCap = LineCap.Round;
                    arrowPen.EndCap = LineCap.Round;
                    g.DrawLine(arrowPen, 7, 26, 25, 26);
                    g.DrawLine(arrowPen, 21, 23, 25, 26);
                    g.DrawLine(arrowPen, 21, 29, 25, 26);
                }
            });
        }

        /// <summary>
        /// أيقونة شاشة سجلات وتقارير الحضور والانصراف (ساعة دائرية وتقويم)
        /// </summary>
        public static Icon GetAttendanceIcon()
        {
            return CreateCustomIcon(Color.FromArgb(67, 56, 202), Color.FromArgb(99, 102, 241), (g, size) =>
            {
                // إطار الساعة الدائري
                using (Pen pen = new Pen(Color.White, 2.2f))
                {
                    g.DrawEllipse(pen, 6, 6, 20, 20);
                }
                // عقارب الساعة تشير إلى وقت محدد
                using (Pen handPen = new Pen(Color.FromArgb(254, 240, 138), 2f))
                {
                    handPen.StartCap = LineCap.Round;
                    handPen.EndCap = LineCap.Round;
                    g.DrawLine(handPen, 16, 16, 16, 10);
                    g.DrawLine(handPen, 16, 16, 21, 16);
                }
                using (SolidBrush dot = new SolidBrush(Color.White))
                {
                    g.FillEllipse(dot, 14.5f, 14.5f, 3f, 3f);
                }
            });
        }

        /// <summary>
        /// أيقونة شاشة إدارة مستخدمي جهاز البصمة (شخص مع بطاقة)
        /// </summary>
        public static Icon GetUserManagementIcon()
        {
            return CreateCustomIcon(Color.FromArgb(30, 58, 138), Color.FromArgb(37, 99, 235), (g, size) =>
            {
                // رأس المستخدم
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(brush, 11, 6, 10, 10);
                }
                // جسم المستخدم
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(6, 18, 20, 12, 180, 180);
                    path.CloseFigure();
                    using (SolidBrush brush = new SolidBrush(Color.White))
                    {
                        g.FillPath(brush, path);
                    }
                }
                // شارة الصلاحية الذهبية
                using (SolidBrush badge = new SolidBrush(Color.FromArgb(251, 191, 36)))
                {
                    g.FillEllipse(badge, 20, 16, 8, 8);
                }
            });
        }

        /// <summary>
        /// أيقونة شاشة إعدادات الجهاز والنظام (ترس إعدادات وشبكة)
        /// </summary>
        public static Icon GetSettingsIcon()
        {
            return CreateCustomIcon(Color.FromArgb(30, 41, 59), Color.FromArgb(71, 85, 105), (g, size) =>
            {
                // ترس عصري
                using (Pen pen = new Pen(Color.White, 3f))
                {
                    g.DrawEllipse(pen, 10, 10, 12, 12);
                }
                using (Pen tooth = new Pen(Color.White, 2.5f))
                {
                    tooth.StartCap = LineCap.Round;
                    tooth.EndCap = LineCap.Round;
                    g.DrawLine(tooth, 16, 5, 16, 27);
                    g.DrawLine(tooth, 5, 16, 27, 16);
                    g.DrawLine(tooth, 8, 8, 24, 24);
                    g.DrawLine(tooth, 8, 24, 24, 8);
                }
                using (SolidBrush center = new SolidBrush(Color.FromArgb(30, 41, 59)))
                {
                    g.FillEllipse(center, 12, 12, 8, 8);
                }
            });
        }

        /// <summary>
        /// أيقونة نافذة اختيار الإصبع
        /// </summary>
        public static Icon GetFingerSelectIcon()
        {
            return CreateCustomIcon(Color.FromArgb(88, 28, 135), Color.FromArgb(126, 34, 206), (g, size) =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 10, 8, 12, 12, 180, 180);
                    g.DrawLine(pen, 10, 14, 10, 24);
                    g.DrawLine(pen, 22, 14, 22, 24);
                    g.DrawArc(pen, 10, 18, 12, 8, 0, 180);
                }
            });
        }

        private static Icon CreateCustomIcon(Color startColor, Color endColor, Action<Graphics, int> drawAction)
        {
            int size = 32;
            using (Bitmap bmp = new Bitmap(size, size))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(Color.Transparent);

                    // خلفية دائرية متدرجة فخمة
                    using (GraphicsPath bgPath = new GraphicsPath())
                    {
                        bgPath.AddEllipse(1, 1, size - 2, size - 2);
                        using (LinearGradientBrush brush = new LinearGradientBrush(
                            new Point(0, 0), new Point(size, size), startColor, endColor))
                        {
                            g.FillPath(brush, bgPath);
                        }
                    }

                    // رسم الرمز المخصص
                    drawAction(g, size);
                }

                IntPtr hIcon = bmp.GetHicon();
                Icon icon = (Icon)Icon.FromHandle(hIcon).Clone();
                DestroyIcon(hIcon);
                return icon;
            }
        }

        #endregion

        #region شعار الشركة (Company Brand Logo)

        private static Image _cachedLogo = null;

        /// <summary>
        /// جلب شعار شركة إبداع سوفت (EBDA3 SOFT) بدقة عالية ومعدل للظهور الأنيق
        /// </summary>
        public static Image GetCompanyLogo()
        {
            if (_cachedLogo != null) return _cachedLogo;

            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] possiblePaths = new string[]
                {
                    System.IO.Path.Combine(baseDir, "Resources", "ebda3_logo.png"),
                    System.IO.Path.Combine(baseDir, "..", "..", "Resources", "ebda3_logo.png"),
                    System.IO.Path.Combine(baseDir, "ebda3_logo.png"),
                    @"d:\FP Manager\DF_Manager\Resources\ebda3_logo.png"
                };

                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        using (var src = Image.FromFile(path))
                        {
                            _cachedLogo = new Bitmap(src);
                            return _cachedLogo;
                        }
                    }
                }
            }
            catch { }

            return null;
        }

        #endregion

        #region أيقونات الأزرار العصرية (Button Bitmaps 18x18)

        public static Bitmap GetRefreshIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 2, 2, 13, 13, 30, 260);
                    g.DrawLine(pen, 13, 2, 15, 6);
                    g.DrawLine(pen, 10, 5, 15, 6);
                }
            });
        }

        public static Bitmap GetSelectAllIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    g.DrawRectangle(pen, 2, 2, 13, 13);
                }
                using (Pen check = new Pen(Color.FromArgb(16, 185, 129), 2.2f))
                {
                    check.StartCap = LineCap.Round;
                    check.EndCap = LineCap.Round;
                    g.DrawLine(check, 4, 9, 8, 13);
                    g.DrawLine(check, 8, 13, 14, 4);
                }
            });
        }

        public static Bitmap GetUploadIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 9, 14, 9, 3);
                    g.DrawLine(pen, 5, 7, 9, 3);
                    g.DrawLine(pen, 13, 7, 9, 3);
                    g.DrawLine(pen, 3, 15, 15, 15);
                }
            });
        }

        public static Bitmap GetExportExcelIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                // ورقة مستند خضراء بحرف X
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(brush, 3, 2, 12, 14);
                }
                using (Pen pen = new Pen(Color.FromArgb(13, 148, 136), 2f))
                {
                    g.DrawLine(pen, 6, 6, 12, 12);
                    g.DrawLine(pen, 12, 6, 6, 12);
                }
            });
        }

        public static Bitmap GetImportExcelIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(brush, 3, 2, 12, 14);
                }
                using (Pen pen = new Pen(Color.FromArgb(2, 132, 199), 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 9, 5, 9, 13);
                    g.DrawLine(pen, 6, 10, 9, 13);
                    g.DrawLine(pen, 12, 10, 9, 13);
                }
            });
        }

        public static Bitmap GetExportDatIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                // قرص حفظ أزرق/بنفسجي
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(brush, 2, 2, 14, 14);
                }
                using (SolidBrush header = new SolidBrush(Color.FromArgb(79, 70, 229)))
                {
                    g.FillRectangle(header, 5, 2, 8, 5);
                    g.FillRectangle(header, 4, 10, 10, 5);
                }
            });
        }

        public static Bitmap GetImportDatIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    g.FillRectangle(brush, 2, 2, 14, 14);
                }
                using (Pen pen = new Pen(Color.FromArgb(124, 58, 237), 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 9, 5, 9, 13);
                    g.DrawLine(pen, 6, 10, 9, 13);
                    g.DrawLine(pen, 12, 10, 9, 13);
                }
            });
        }

        public static Bitmap GetDeleteIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                // سلة مهملات واضحة
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 3, 5, 15, 5);
                    g.DrawLine(pen, 7, 3, 11, 3);
                    g.DrawLine(pen, 5, 5, 5, 15);
                    g.DrawLine(pen, 13, 5, 13, 15);
                    g.DrawLine(pen, 5, 15, 13, 15);
                    g.DrawLine(pen, 8, 7, 8, 13);
                    g.DrawLine(pen, 10, 7, 10, 13);
                }
            });
        }

        public static Bitmap GetAddIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2.2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 9, 3, 9, 15);
                    g.DrawLine(pen, 3, 9, 15, 9);
                }
            });
        }

        public static Bitmap GetEditIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 4, 14, 14, 4);
                    g.DrawLine(pen, 12, 2, 16, 6);
                    g.DrawLine(pen, 3, 15, 6, 15);
                }
            });
        }

        public static Bitmap GetClearIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 3, 3, 12, 12, 45, 270);
                    g.DrawLine(pen, 12, 3, 15, 6);
                    g.DrawLine(pen, 10, 6, 15, 6);
                }
            });
        }

        public static Bitmap GetEnrollFingerIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 1.6f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 4, 3, 10, 8, 200, 140);
                    g.DrawArc(pen, 3, 6, 12, 8, 200, 140);
                    g.DrawArc(pen, 5, 9, 8, 6, 180, 180);
                    g.DrawLine(pen, 9, 11, 9, 15);
                }
            });
        }

        public static Bitmap GetAdminUnlockIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 5, 2, 8, 8, 180, 180);
                    g.DrawRectangle(pen, 3, 7, 12, 9);
                    g.DrawLine(pen, 9, 10, 9, 13);
                }
            });
        }

        public static Bitmap GetSettingsGearIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    g.DrawEllipse(pen, 5, 5, 8, 8);
                    g.DrawLine(pen, 9, 2, 9, 16);
                    g.DrawLine(pen, 2, 9, 16, 9);
                    g.DrawLine(pen, 4, 4, 14, 14);
                    g.DrawLine(pen, 4, 14, 14, 4);
                }
            });
        }

        public static Bitmap GetExitIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    // باب وخروج
                    g.DrawLine(pen, 4, 3, 11, 3);
                    g.DrawLine(pen, 4, 3, 4, 15);
                    g.DrawLine(pen, 4, 15, 11, 15);
                    // سهم خروج
                    g.DrawLine(pen, 8, 9, 15, 9);
                    g.DrawLine(pen, 12, 6, 15, 9);
                    g.DrawLine(pen, 12, 12, 15, 9);
                }
            });
        }

        public static Bitmap GetPingIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawArc(pen, 2, 2, 14, 14, 220, 100);
                    g.DrawArc(pen, 5, 5, 8, 8, 220, 100);
                }
                using (SolidBrush dot = new SolidBrush(Color.White))
                {
                    g.FillEllipse(dot, 7.5f, 11.5f, 3f, 3f);
                }
            });
        }

        public static Bitmap GetConnectIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, 10, 2, 5, 9);
                    g.DrawLine(pen, 5, 9, 10, 9);
                    g.DrawLine(pen, 8, 9, 7, 16);
                }
            });
        }

        public static Bitmap GetDisconnectIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    // دائرة طاقة مفتوحة
                    g.DrawArc(pen, 3, 4, 12, 12, 135, 270);
                    // خط عمودي
                    g.DrawLine(pen, 9, 1, 9, 7);
                    // خط قطع قطري مائل أحمر/أبيض
                    g.DrawLine(pen, 2, 16, 16, 2);
                }
            });
        }

        public static Bitmap GetReportIcon()
        {
            return CreateButtonIcon(18, g =>
            {
                using (Pen pen = new Pen(Color.White, 1.8f))
                {
                    g.DrawRectangle(pen, 3, 2, 12, 14);
                    g.DrawLine(pen, 6, 6, 12, 6);
                    g.DrawLine(pen, 6, 9, 12, 9);
                    g.DrawLine(pen, 6, 12, 10, 12);
                }
            });
        }

        private static Bitmap CreateButtonIcon(int size, Action<Graphics> drawAction)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                drawAction(g);
            }
            return bmp;
        }

        #endregion
    }
}
