using System;
using System.Collections.Generic;
using DF_Manager.Helpers;
using DF_Manager.Models;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// خدمة إدارة حسابات مستخدمي جهاز البصمة (إضافة، تعديل، حذف، صلاحيات، وتسجيل بصمات)
    /// </summary>
    public class UserManagementService
    {
        /// <summary>
        /// قراءة كافة المستخدمين وقوالب بصماتهم المسجلة من ذاكرة الجهاز
        /// (تستخدم القارئ الموحّد ZkDeviceReader لمنع تكرار منطق قراءة القوالب)
        /// </summary>
        public List<UserGridModel> GetAllUsers(CZKEMClass zk)
        {
            var list = new List<UserGridModel>();
            if (zk == null) return list;

            try
            {
                zk.EnableDevice(1, false);

                List<DeviceUserRecord> users = ZkDeviceReader.ReadAllUsers(zk);

                foreach (var user in users)
                {
                    if (user == null || string.IsNullOrWhiteSpace(user.EnrollNumber)) continue;

                    list.Add(new UserGridModel
                    {
                        EnrollNumber = user.EnrollNumber,
                        Name = user.Name ?? string.Empty,
                        Privilege = user.Privilege,
                        Password = user.Password ?? string.Empty,
                        CardNumber = user.CardNumber ?? string.Empty,
                        IsEnabled = user.Enabled,
                        FingerprintCount = user.FingerprintCount
                    });
                }
            }
            catch (Exception ex)
            {
                AppLogger.Error("تعذر قراءة مستخدمي جهاز البصمة", ex);
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }

            return list;
        }

        /// <summary>
        /// حفظ مستخدم جديد أو تحديث بيانات مستخدم حالي
        /// </summary>
        public bool SaveOrUpdateUser(CZKEMClass zk, string enroll, string name, string pwd, string card, int privilege, bool isEnabled, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, false);

                // إرسال البطاقة دائماً حتى لو كانت فارغة لمنع بقاء بطاقة المستخدم السابق في مخزن SDK
                try
                {
                    zk.SetStrCardNumber((card ?? string.Empty).Trim());
                }
                catch { }

                bool userSet = zk.SSR_SetUserInfo(1, enroll, name ?? "", pwd ?? "", privilege, isEnabled);

                // دعم تكميلي للأجهزة القديمة في حال لم تدعم SSR_SetUserInfo
                if (!userSet && int.TryParse(enroll, out int intEnroll))
                {
                    try
                    {
                        userSet = zk.SetUserInfo(1, intEnroll, name ?? "", pwd ?? "", privilege, isEnabled);
                    }
                    catch { }
                }

                if (!userSet)
                {
                    int errCode = 0;
                    try { zk.GetLastError(ref errCode); } catch { }
                    error = $"فشل حفظ بيانات المستخدم في الجهاز (رمز الخطأ: {errCode})";
                    return false;
                }

                zk.RefreshData(1);
                try { zk.Beep(1); } catch { }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// حذف مستخدم وبصماته من جهاز البصمة
        /// </summary>
        public bool DeleteUser(CZKEMClass zk, string enrollNumber, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, false);

                // 1. تجربة الدالة الحديثة للأرقام النصية والحديثة
                bool ok = false;
                try
                {
                    ok = zk.SSR_DeleteEnrollData(1, enrollNumber, 12);
                }
                catch { }

                // 2. تجربة الدالة القديمة كخيار احتياطي إذا فشلت الأولى
                if (!ok && int.TryParse(enrollNumber, out int intEnroll))
                {
                    try
                    {
                        ok = zk.DeleteEnrollData(1, intEnroll, 1, 12);
                    }
                    catch { }
                }

                if (ok)
                {
                    zk.RefreshData(1);
                }
                else
                {
                    int errCode = 0;
                    try { zk.GetLastError(ref errCode); } catch { }
                    error = $"فشل الحذف من الجهاز (رمز الخطأ: {errCode})";
                }
                return ok;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// إلغاء صلاحية المشرف وتحويل الحساب إلى مستخدم عادي (فك قفل الجهاز)
        /// </summary>
        public bool ClearAdminPrivilege(CZKEMClass zk, UserGridModel user, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, false);

                bool ok = zk.SSR_SetUserInfo(1, user.EnrollNumber, user.Name, user.Password, 0, user.IsEnabled);
                if (ok)
                {
                    zk.RefreshData(1);
                }
                return ok;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// بدء عملية تسجيل بصمة إصبع جديدة على حساس الجهاز
        /// </summary>
        public bool StartEnrollFingerprint(CZKEMClass zk, string enrollNumber, int fingerIndex, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, true); // فك القفل ليتمكن الموظف من البصم
                return zk.StartEnrollEx(enrollNumber, fingerIndex, 1);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
